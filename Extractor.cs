using System.Text;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using NLog;


public class StopOnLargeGapStrategy : ITextExtractionStrategy {
	private readonly float _startX;
	private readonly float _startY;
	private readonly float _width;
	private readonly float _gapThreshold;

	private bool started = false;
	private bool stopped = false;
	private float lastBaselineY = 0f;

	private readonly List<TextChunk> chunks = new List<TextChunk>();
	private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
	public StopOnLargeGapStrategy(float startX, float startY, float width, float gapThreshold) {
		_startX = startX;
		_startY = startY;
		_width = width;
		_gapThreshold = gapThreshold;
	}

    // Inside StopOnLargeGapStrategy.cs

    private StringBuilder currentWordBuffer = new StringBuilder();
    private float lastCurX = -1f;
    private float lastCurY = -1f;
    private float charWidthTolerance = 25.0f; // Adjust based on font size/spacing

    public void EventOccurred(IEventData data, EventType type) {
        if (stopped) return;
        if (type == EventType.RENDER_TEXT) {
            TextRenderInfo tri = (TextRenderInfo)data;
            string text = tri.GetText();
            if (string.IsNullOrEmpty(text)) return;

            var baseline = tri.GetBaseline();
            Vector baselineStart = baseline.GetStartPoint();
            float curX = baselineStart.Get(Vector.I1);
            float curY = baselineStart.Get(Vector.I2);

            if (!started) {
                if (curX >= _startX && curY <= _startY)
                    started = true;
                else
                    return;
            }

            if (lastBaselineY > 0) {
                float gap = lastBaselineY - curY;
                if (gap > _gapThreshold) {
                    stopped = true;
                    return;
                }
            }

            bool inXlimits = curX >= _startX && curX <= _startX + _width;
            if (inXlimits) {
                // If Y changed or there's a large horizontal gap, flush the previous word/chunk
                if (Math.Abs(curY - lastCurY) > 2f || (lastCurX > 0 && (curX - lastCurX) > charWidthTolerance)) {
                    FlushCurrentChunk(baselineStart, lastCurY);
                }

                currentWordBuffer.Append(text);
                lastCurX = baseline.GetEndPoint().Get(0);
                lastCurY = curY;
                lastBaselineY = curY;
            }
        }
    }

    private void FlushCurrentChunk(Vector startPoint, float baselineY) {
        if (currentWordBuffer.Length > 0) {
            string accumulatedText = currentWordBuffer.ToString();
            Rectangle bounds = new Rectangle(lastCurX - 10, baselineY, 10, 10); // approximate bounds or calculate precisely

            TextChunk tc = new TextChunk(
                text: accumulatedText,
                startPoint: startPoint,
                baselineY: baselineY,
                bounds: bounds,
                textRenderMode: 0
            );
            chunks.Add(tc);
            currentWordBuffer.Clear();
        }
    }

    // NEW METHOD – 100% safe, no graphics state needed



    public string GetResultantText() {
		if (chunks.Count == 0) return "";

		StringBuilder sb = new StringBuilder();

		// Use the grouping method to organize chunks into lines
		var lines = GetChunksByYgroup(chunks);

		foreach (var line in lines) {
			// Join all chunks in this specific Y-level, sorted Left-to-Right
			string lineText = string.Join(" ", line.OrderBy(c => c.StartPoint.Get(Vector.I1)).Select(c => c.Text));
			sb.AppendLine(lineText);
		}
		return sb.ToString();
	}

	// --- ADDED GROUPING LOGIC ---
	public IEnumerable<IGrouping<float, TextChunk>> GetChunksByYgroup(List<TextChunk> inputChunks, int precision = 1) {
		return inputChunks
			.GroupBy(c => (float)Math.Round(c.BaselineY, precision))
			.OrderByDescending(g => g.Key); // Top of page to bottom
	}

	public Rectangle GetCollectedTextBounds() {
		if (chunks.Count == 0) return null;
		float left = float.MaxValue, bottom = float.MaxValue;
		float right = float.MinValue, top = float.MinValue;
		foreach (var c in chunks) {
			Rectangle r = c.Bounds;
			left = Math.Min(left, r.GetLeft());
			bottom = Math.Min(bottom, r.GetBottom());
			right = Math.Max(right, r.GetRight());
			top = Math.Max(top, r.GetTop());
		}
		float pad = 2.0f; // Minimal padding for the bounding box
		return new Rectangle(left - pad, bottom - pad, (right - left) + pad * 2, (top - bottom) + pad * 2);
	}
	// Required interface members
	public ICollection<EventType> GetSupportedEvents() => null;
	public void BeginTextBlock() { }
	public void EndTextBlock() { }
	public void RenderImage(ImageRenderInfo data) { }
	public void RenderText(TextRenderInfo renderInfo) { }
}


public class TextChunk {
	public string Text { get; }
	public Vector StartPoint { get; }
	public float BaselineY { get; }      // pre-captured Y


	public Rectangle Bounds { get; }     // pre-captured bounding box
	public int TextRenderMode { get; }

	public TextChunk(string text, Vector startPoint, float baselineY, Rectangle bounds, int textRenderMode) {
		Text = text;
		StartPoint = startPoint;
		BaselineY = baselineY;
		Bounds = bounds;
		TextRenderMode = textRenderMode;
	}
}