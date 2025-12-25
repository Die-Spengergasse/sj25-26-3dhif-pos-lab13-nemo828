using Lab13_Busnetz.model;

namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            var busnetz = new Busnetz();

            var linie1 = new Buslinien("23", "Herr Schmidt");
            linie1.AddHaltestelle(new Haltestellen("Stadtpark", "07:30"));
            linie1.AddHaltestelle(new Haltestellen("Einkaufszentrum", "07:40"));

            var linie2 = new Buslinien("17", "Herr Schmidt");
            linie2.AddHaltestelle(new Haltestellen("Flughafen", "06:45"));

            var linie3 = new Buslinien("9", "Frau Weber");
            linie3.AddHaltestelle(new Haltestellen("Krankenhaus", "08:30"));

            busnetz.AddLinien(linie1);
            busnetz.AddLinien(linie2);
            busnetz.AddLinien(linie3);
            var result = busnetz.getHalteStellteVonFahrer("Herr Schmidt");

            Assert.Equal(3, result.Count); 
            Assert.Contains(result, h => h.Name == "Stadtpark");
            Assert.Contains(result, h => h.Name == "Einkaufszentrum");
            Assert.Contains(result, h => h.Name == "Flughafen");
        }

        [Fact]
        public void TestGetHaltestellenVonFahrer_FahrerOhneHaltestellen()
        {
            var busnetz = new Busnetz();
            var linie = new Buslinien("23", "Herr Schmidt");
            busnetz.AddLinien(linie);

            var result = busnetz.getHalteStellteVonFahrer("Frau Maier");
            Assert.Empty(result);
            Assert.Equal(0, result.Count);
        }

    }
}

