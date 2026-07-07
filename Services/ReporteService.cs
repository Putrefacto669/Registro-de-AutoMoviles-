using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RegistroVehicular.Models;

namespace RegistroVehicular.Services
{
    /// <summary>
    /// Genera reportes de vehículos en formato PDF y Excel.
    /// </summary>
    public class ReporteService
    {
        public ReporteService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        /// <summary>
        /// Genera un reporte PDF con el listado de vehículos y devuelve los bytes del archivo.
        /// </summary>
        public byte[] GenerarPdfVehiculos(List<Vehiculo> vehiculos)
        {
            var documento = Document.Create(contenedor =>
            {
                contenedor.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(30);
                    pagina.DefaultTextStyle(x => x.FontSize(10));

                    pagina.Header().Column(col =>
                    {
                        col.Item().Text("Registro Vehicular - Reporte de Vehículos")
                            .FontSize(18).Bold();
                        col.Item().Text($"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(5).LineHorizontal(1);
                    });

                    pagina.Content().PaddingTop(10).Table(tabla =>
                    {
                        tabla.ColumnsDefinition(columnas =>
                        {
                            columnas.ConstantColumn(50);  // Placa
                            columnas.RelativeColumn(2);   // Marca/Modelo
                            columnas.ConstantColumn(40);   // Año
                            columnas.RelativeColumn(2);   // Propietario
                            columnas.ConstantColumn(60);   // Estado
                        });

                        tabla.Header(encabezado =>
                        {
                            void Celda(string texto) => encabezado.Cell().Element(c => c
                                .Background(Colors.Grey.Darken3).Padding(4))
                                .Text(texto).FontColor(Colors.White).Bold();

                            Celda("Placa");
                            Celda("Marca / Modelo");
                            Celda("Año");
                            Celda("Propietario");
                            Celda("Estado");
                        });

                        foreach (var v in vehiculos)
                        {
                            tabla.Cell().Border(1).Padding(4).Text(v.Placa);
                            tabla.Cell().Border(1).Padding(4).Text($"{v.Marca} {v.Modelo}");
                            tabla.Cell().Border(1).Padding(4).Text(v.Anio.ToString());
                            tabla.Cell().Border(1).Padding(4).Text(v.Propietario?.NombreCompleto() ?? "-");
                            tabla.Cell().Border(1).Padding(4).Text(v.Estado.ToString());
                        }
                    });

                    pagina.Footer().AlignCenter().Text(texto =>
                    {
                        texto.Span("Página ");
                        texto.CurrentPageNumber();
                        texto.Span(" de ");
                        texto.TotalPages();
                    });
                });
            });

            return documento.GeneratePdf();
        }

        /// <summary>
        /// Genera un reporte Excel con el listado de vehículos y devuelve los bytes del archivo.
        /// </summary>
        public byte[] GenerarExcelVehiculos(List<Vehiculo> vehiculos)
        {
            using var libro = new XLWorkbook();
            var hoja = libro.Worksheets.Add("Vehículos");

            // Encabezados
            string[] encabezados = { "Placa", "Marca", "Modelo", "Año", "Color", "Chasis", "Tipo", "Estado", "Propietario", "DPI Propietario", "Fecha Registro" };
            for (int i = 0; i < encabezados.Length; i++)
            {
                var celda = hoja.Cell(1, i + 1);
                celda.Value = encabezados[i];
                celda.Style.Font.Bold = true;
                celda.Style.Fill.BackgroundColor = XLColor.FromHtml("#333333");
                celda.Style.Font.FontColor = XLColor.White;
            }

            // Filas de datos
            int fila = 2;
            foreach (var v in vehiculos)
            {
                hoja.Cell(fila, 1).Value = v.Placa;
                hoja.Cell(fila, 2).Value = v.Marca;
                hoja.Cell(fila, 3).Value = v.Modelo;
                hoja.Cell(fila, 4).Value = v.Anio;
                hoja.Cell(fila, 5).Value = v.Color;
                hoja.Cell(fila, 6).Value = v.NumeroChasis;
                hoja.Cell(fila, 7).Value = v.Tipo.ToString();
                hoja.Cell(fila, 8).Value = v.Estado.ToString();
                hoja.Cell(fila, 9).Value = v.Propietario?.NombreCompleto() ?? "-";
                hoja.Cell(fila, 10).Value = v.Propietario?.DPI ?? "-";
                hoja.Cell(fila, 11).Value = v.FechaRegistro.ToString("dd/MM/yyyy");
                fila++;
            }

            hoja.Columns().AdjustToContents();
            hoja.SheetView.FreezeRows(1);

            using var flujo = new MemoryStream();
            libro.SaveAs(flujo);
            return flujo.ToArray();
        }
    }
}
