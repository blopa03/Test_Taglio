using netDxf;
using TestModel;
using Point = TestModel.Point;


namespace TestRepositorio
{
    public class ProfiloRepository : IProfiloRepository
    {
        public async Task<RootModel> Get()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(basePath, "Template", "Taglio_slab01.dxf");
            var dxf = DxfDocument.Load(filePath);
            var edge = dxf.Entities.Polylines3D.FirstOrDefault(x => x.Layer.Name.Equals("Edge", StringComparison.OrdinalIgnoreCase));
            var pointList = edge?.Vertexes.Select(x => new Point
            {
                X = x.X,
                Y = x.Y,
            });
            var res = new RootModel()
            {
                Outline = new Outline()
                {
                    Points = [.. pointList]
                }
            };
            return res;
        }

    }
}
