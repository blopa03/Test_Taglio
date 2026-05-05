namespace TestUnitTestTaglio
{
    public class UnitTest_ProfiloRepository
    {
        [Test]
        public async Task TestQuantity()
        {
            var repo = new TestRepositorio.ProfiloRepository();         
            var res = await repo.Get();
            Assert.That(res.Outline.Points.Count, Is.EqualTo(688));

            Assert.Pass();
        }
    }
}
