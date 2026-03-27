using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using NLog;
using static SpatialPdfParser.XmlMapProcessor;
using Rectangle = iText.Kernel.Geom.Rectangle;

public enum LabelLocation
{
    TOP_LEFT, TOP_RIGHT, BOTTOM_LEFT, BOTTOM_RIGHT,
    LOWER_LEFT_CORNER, LOWER_RIGHT_CORNER,
    UPPER_LEFT_CORNER, UPPER_RIGHT_CORNER,
    MIDDLE_TOP, MIDDLE_BOTTOM,
    BOTTOM_LEFT_and_TOP_RIGHT,
    BOTTOM_LEFT_and_TOP_RIGHT_NODECIMAL
}
#region Render class
/// <summary>
/// Provides static methods for drawing borders and coordinate labels on PDF documents, as well as utilities for loading
/// and saving PDF files in various formats.
/// </summary>
/// <remarks>The Render class offers helper methods for annotating PDF documents with visual elements such as
/// borders and coordinate labels, primarily for debugging or highlighting regions of interest. It also includes utility
/// functions for loading PDF documents from files or byte arrays and for exporting PDF documents to byte arrays. All
/// methods are static and thread safety depends on the usage of the underlying PDF document objects.</remarks>
public static class Render
{
    private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
    #region DrawBoarder
    /// <summary>
    /// Draws a red rectangular border on the specified page of a PDF document.
    /// </summary>
    /// <remarks>The border is drawn using a red stroke with a width of 1 point. If the specified rectangle is
    /// null, the method does nothing.</remarks>
    /// <param name="document">The PDF document on which to draw the border. Must not be null.</param>
    /// <param name="rectangle">The rectangle that defines the position and size of the border. If null, no border is drawn.</param>
    /// <param name="pageNumber">The one-based page number of the PDF document where the border will be drawn. Defaults to 1.</param>
    public static void DrawBorder(PdfDocument document, Rectangle rectangle, int pageNumber = 1)
    {
        if (rectangle == null) return;
        //if(rectangle!=null)
        //Logger.Debug($"Drawing border on page {pageNumber} at rect x={rectangle.GetX()}:y={rectangle.GetY()} w={rectangle.GetWidth()}:h={rectangle.GetHeight()}");
        PdfCanvas canvas = new(document.GetPage(pageNumber));
        canvas.SetStrokeColor(DeviceRgb.RED)
            .SetLineWidth(1f)
            .Rectangle(rectangle.GetX(), rectangle.GetY(), rectangle.GetWidth(), rectangle.GetHeight())
            .Stroke();
    }
    #endregion
    #region DrawBorderOnBytes
    /// <summary>
    /// Draws borders around specified text blocks on a PDF document represented by a byte array, and optionally adds
    /// labels to the corners of each block.
    /// </summary>
    /// <remarks>The method processes the entire PDF in memory and returns a new byte array; the original
    /// input is not modified. The output PDF will have visible borders (and labels, if enabled) on the specified pages
    /// and regions. This method requires that the input PDF is valid and that all specified blocks refer to valid page
    /// numbers within the document.</remarks>
    /// <param name="sourceBytes">The byte array containing the source PDF document to modify. Must not be null.</param>
    /// <param name="blocks">A list of text blocks specifying the regions on the PDF where borders should be drawn. Each block must include
    /// position, size, and page number information. Must not be null.</param>
    /// <param name="showLabels">If set to <see langword="true"/>, labels are added to the corners of each bordered block; otherwise, only
    /// borders are drawn. The default is <see langword="false"/>.</param>
    /// <returns>A byte array containing the modified PDF document with borders (and optional labels) drawn around the specified
    /// text blocks.</returns>
    public static byte[] DrawBordersOnBytes(byte[] sourceBytes, List<PdfTextBlock> blocks, bool showLabels = false)
    {
        using var inputStream = new MemoryStream(sourceBytes);
        using var outputStream = new MemoryStream();
        using (var reader = new PdfReader(inputStream))
        using (var writer = new PdfWriter(outputStream))
        using (var pdfDoc = new PdfDocument(reader, writer))
        {
            foreach (var block in blocks) // 2. Loop through text blocks and call  DrawBorder method
            {
                var rect = new iText.Kernel.Geom.Rectangle((float)block.X, (float)block.Y, (float)block.Width, (float)block.Height);
                Render.DrawBorder(pdfDoc, rect, block.PageNumber);
                if (showLabels) Render.DrawCornerLabel(pdfDoc, rect, LabelLocation.BOTTOM_LEFT_and_TOP_RIGHT_NODECIMAL, block.PageNumber);
            }

        }
        return outputStream.ToArray();// because of using outputstream is flushed (closed)
    }
    #endregion
    #region GetBoldFontForAnnotation
    private static PdfFont GetBoldFontForAnnotation()
    {
        return PdfFontFactory.CreateFont(
            StandardFonts.HELVETICA_BOLD,
            PdfEncodings.WINANSI,
            PdfFontFactory.EmbeddingStrategy.FORCE_NOT_EMBEDDED);   // this is the key
    }
    /// <summary>
    ///Draws a coordinate label in a specified corner or corners of a PDF page, indicating the position of a rectangle.			
    /// </summary>
    /// <remarks>The label displays the coordinates of the rectangle in the specified corner(s) using a bold font
    /// and a contrasting background for visibility. If the location is set to display labels without decimals, coordinates
    /// are rounded to the nearest integer. The method does not modify the rectangle or document structure beyond drawing
    /// the label.</remarks>
    /// <param name="document">The PDF document to which the label will be added.</param>
    /// <param name="rect">The rectangle whose coordinates are displayed in the label.</param>
    /// <param name="location">The location on the page where the label will be drawn. Determines which corner(s) display the coordinate label.</param>
    /// <param name="pageNumber">The page number in the PDF document where the label will be drawn. Defaults to 1.</param>
    public static void DrawCornerLabel(PdfDocument document, Rectangle rect, LabelLocation location, int pageNumber = 1)
    {
        PdfCanvas canvas = new(document.GetPage(pageNumber));
        //PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        PdfFont font = GetBoldFontForAnnotation();
        float fontSize = 8f;
        void DrawLabel(string text, float x, float y)
        {// Helper to draw label with white text on black background at given position
         //	if (surpressDecimals) {text=int.Parse(text).ToString();}
            float textWidth = font.GetWidth(text, fontSize);
            float textHeight = font.GetAscent(text, fontSize) - font.GetDescent(text, fontSize);

            canvas.SaveState();// Draw black rectangle background
            canvas.SetFillColor(ColorConstants.BLACK);
            canvas.Rectangle(x, y, textWidth, textHeight);
            canvas.Fill();
            canvas.RestoreState();
            canvas.BeginText(); // Draw white text over rectangle
            canvas.SetFontAndSize(font, fontSize);
            canvas.SetFillColor(ColorConstants.WHITE);
            canvas.SetTextMatrix(x, y);
            canvas.ShowText(text);
            canvas.EndText();
        }

        switch (location)
        {
            case LabelLocation.BOTTOM_LEFT:
                DrawLabel($"({rect.GetX():0.##}, {rect.GetY():0.##})", rect.GetX(), rect.GetY() - fontSize - 2);
                break;
            case LabelLocation.TOP_RIGHT:
                string topRightText = $"({rect.GetRight():0.##}, {rect.GetTop():0.##})";
                float textWidth = font.GetWidth(topRightText, fontSize);
                DrawLabel(topRightText, rect.GetRight() - textWidth, rect.GetTop() + 2);
                break;
            case LabelLocation.BOTTOM_LEFT_and_TOP_RIGHT:

                DrawLabel($"{rect.GetX():0.##}, {rect.GetY():0.##}",
                rect.GetX(), rect.GetY() - fontSize - 3);

                string tr2 = $"{rect.GetRight():0.##},{rect.GetTop():0.##}";
                float w2 = font.GetWidth(tr2, fontSize);
                DrawLabel(tr2,
                    rect.GetRight() - w2, rect.GetTop() + 3);
                break;
            case LabelLocation.BOTTOM_LEFT_and_TOP_RIGHT_NODECIMAL:
                if (rect == null)
                {
                    Logger.Error("empty bounding box @ presented to draw label");
                    break;
                }
                DrawLabel($"{rect.GetX():0}, {rect.GetY():0}",
                rect.GetX(), rect.GetY() - 7);

                string tr3 = $"{rect.GetRight():0},{rect.GetTop():0}";
                float w3 = font.GetWidth(tr3, fontSize);
                DrawLabel(tr3, rect.GetRight() - w3, rect.GetTop() + 1);
                break;
        }

    }
    #endregion
    #region PdfDocumentFromFile
    /// <summary>
    /// Creates a new PdfDocument instance by loading a PDF file from the specified absolute file path.
    /// </summary>
    /// <param name="absolutePath">The absolute path to the PDF file to open. The file must exist and be accessible.</param>
    /// <returns>A PdfDocument representing the contents of the specified PDF file.</returns>
    public static PdfDocument PdfDocumentFromFile(string absolutePath)
    {
        PdfReader reader = new PdfReader(absolutePath);
        PdfDocument pdf = new PdfDocument(reader);
        return pdf;
    }
    #endregion pdfDocumentfromFile
    #region GetBytesFromPdf
    public static byte[] GetBytesFromPdf(string sourcePath)
    {
        using (var ms = new MemoryStream())
        {
            var writer = new iText.Kernel.Pdf.PdfWriter(ms); // 2. Create the Writer linked to that stream
            var reader = new iText.Kernel.Pdf.PdfReader(sourcePath);
            using (var pdfDocument = new iText.Kernel.Pdf.PdfDocument(reader, writer))  // 3. Create the Document linked to that writer
            {
                pdfDocument.Close();     //  Close the document INSIDE the using(ms) block
            }
            return ms.ToArray();//Now the stream contains the data!
        }
    }
    #endregion
    #region PdfFromBytes(byte[] bytes)
    /// <summary>
    /// Creates a new PDF document from the specified byte array.
    /// </summary>
    /// <remarks>The caller is responsible for disposing the returned PdfDocument when it is no longer needed.
    /// The input byte array must contain a valid PDF file; otherwise, an exception may be thrown during
    /// loading.</remarks>
    /// <param name="bytes">A byte array containing the PDF file data to load. Cannot be null.</param>
    /// <returns>A PdfDocument instance representing the loaded PDF document.</returns>
    public static PdfDocument PdfFromBytes(byte[] bytes)
    {
        MemoryStream stream = new MemoryStream(bytes);
        iText.Kernel.Pdf.PdfReader reader = new(stream);
        return new PdfDocument(reader);
    }
    #endregion

}
#endregion


