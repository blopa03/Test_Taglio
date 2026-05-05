namespace TestModel
{
    public class RootModel
    {
        public Outline Outline { get; set; }
    }

    public class Outline
    {
        public List<Point>? Points { get; set; }
    }

    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }
    }

}
