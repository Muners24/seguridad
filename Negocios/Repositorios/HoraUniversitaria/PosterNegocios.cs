using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using A = DocumentFormat.OpenXml.Drawing;
using Entidades.Modelos.HoraUniversitaria;
using Datos.IRepositorios.HoraUniversitaria;

namespace Datos.Repositorios.HoraUniversitaria
{
    public class PosterNegocios
    {
        private readonly IActividadRepositorio _actividadRepositorio;

        public PosterNegocios(IActividadRepositorio actividadRepositorio)
        {
            _actividadRepositorio = actividadRepositorio;

        }

        private const long PosterWidthEmu = 16 * 914400;
        private const long PosterHeightEmu = 23 * 914400;

        public async Task<byte[]> GenerarPoster(int idHoraUniversitaria)
        {
            List<E_Actividad> actividades = (await _actividadRepositorio.ObtenerTodasLasActividadesHU(idHoraUniversitaria)).ToList();

            using MemoryStream ms = new();

            // Abrir y modificar presentación dentro del using
            using (PresentationDocument pres = PresentationDocument.Create(ms, PresentationDocumentType.Presentation))
            {
                PresentationPart presPart = pres.AddPresentationPart();
                presPart.Presentation = new Presentation();

                presPart.Presentation.SlideSize = new SlideSize()
                {
                    Cx = (Int32Value)PosterWidthEmu,
                    Cy = (Int32Value)PosterHeightEmu,
                    Type = SlideSizeValues.Custom
                };

                SlidePart slidePart = presPart.AddNewPart<SlidePart>();
                slidePart.Slide = new Slide(new CommonSlideData(new ShapeTree()));

                presPart.Presentation.SlideIdList = new SlideIdList();
                uint slideId = 256;
                SlideId newSlideId = new SlideId()
                {
                    Id = slideId,
                    RelationshipId = presPart.GetIdOfPart(slidePart)
                };
                presPart.Presentation.SlideIdList.Append(newSlideId);

                ShapeTree shapeTree = slidePart.Slide.CommonSlideData.ShapeTree;

                // Inserta logos
                InsertarImagen(slidePart, "wwwroot/Imagenes/logo_uabc.png", 600000, 600000, 1380000, 1860000, 1);
                InsertarImagen(slidePart, "wwwroot/Imagenes/logo_fiad.png", 2600000, 600000, 1380000, 1860000, 2);

                // Títulos
                string text = "Facultad de Ingeniería, Arquitectura y Diseño";

                long w;
                w = 8500000;
                shapeTree.AppendChild(CreateTextBox(3, "FacultyTitle", PosterWidthEmu - w - 300000, 600000,
                    w, 500000, text, 30, "707070", true, A.TextAlignmentTypeValues.Right));

                text = "HORA UNIVERSITARIA";
                w = 10000000;
                shapeTree.AppendChild(CreateTextBox(4, "MainTitle", PosterWidthEmu - w - 300000, 1300000,
                    w, 1000000, text, 70, "2F3C7E", true, A.TextAlignmentTypeValues.Right));

                // Actividades en dos columnas
                long startX = 500000;
                long startY = 3500000;
                long cardWidth = (PosterWidthEmu / 2) - 600000;
                long cardHeight = 3000000;
                long verticalSpacing = 3000000;

                int col = 0, row = 0;
                uint shapeId = 5;

                foreach (var actividad in actividades)
                {
                    long x = startX + col * (cardWidth + 500000);
                    long y = startY + row * verticalSpacing;

                    string texto = $"{actividad.NombreActividad}\n{actividad.Horario}\n{actividad.LugarAsignado}\n{actividad.DatosPonente}";
                    shapeTree.AppendChild(CreateTextBox(shapeId++, $"Actividad_{actividad.IdActividad}", x, y, cardWidth, cardHeight, texto, 20, "333333", false, A.TextAlignmentTypeValues.Center));

                    col++;
                    if (col > 1)
                    {
                        col = 0;
                        row++;
                    }
                }

                slidePart.Slide.Save();
                presPart.Presentation.Save();
            } 

            return ms.ToArray();
        }

        private Shape CreateTextBox(uint id, string name, long x, long y, long cx, long cy,
    string text, double fontSize, string fontColorHex, bool isBold, A.TextAlignmentTypeValues alignment)
        {
            var runProps = new A.RunProperties()
            {
                Bold = isBold,
                FontSize = (int)(fontSize * 100)
            };
            runProps.Append(
                new A.SolidFill(new A.RgbColorModelHex() { Val = fontColorHex }),
                new A.LatinFont() { Typeface = "Arial" }
            );

            return new Shape(
                new NonVisualShapeProperties(
                    new NonVisualDrawingProperties() { Id = id, Name = name },
                    new NonVisualShapeDrawingProperties(new A.ShapeLocks() { NoGrouping = true }),
                    new ApplicationNonVisualDrawingProperties()),
                new ShapeProperties(
                    new A.Transform2D(
                        new A.Offset() { X = x, Y = y },
                        new A.Extents() { Cx = cx, Cy = cy })),
                new TextBody(
                    new A.BodyProperties() { Anchor = A.TextAnchoringTypeValues.Top },
                    new A.ListStyle(),
                    new A.Paragraph(
                        new A.ParagraphProperties() { Alignment = alignment },
                        new A.Run(runProps, new A.Text(text))
                    )
                )
            );
        }

        private void InsertarImagen(SlidePart slidePart, string imagePath, long x, long y, long cx, long cy, uint shapeId)
        {
            ImagePart imagePart = slidePart.AddImagePart(ImagePartType.Png);

            using (FileStream stream = new FileStream(imagePath, FileMode.Open))
            {
                imagePart.FeedData(stream);
            }

            string imagePartId = slidePart.GetIdOfPart(imagePart);

            var picture = new Picture(
                new NonVisualPictureProperties(
                    new NonVisualDrawingProperties() { Id = shapeId, Name = "Imagen" },
                    new NonVisualPictureDrawingProperties(new A.PictureLocks() { NoChangeAspect = true }),
                    new ApplicationNonVisualDrawingProperties()
                ),
                new BlipFill(
                    new A.Blip() { Embed = imagePartId },
                    new A.Stretch(new A.FillRectangle())
                ),
                new ShapeProperties(
                    new A.Transform2D(
                        new A.Offset() { X = x, Y = y },
                        new A.Extents() { Cx = cx, Cy = cy }
                    ),
                    new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle }
                )
            );

            slidePart.Slide.CommonSlideData.ShapeTree.Append(picture);
        }


    }
}
