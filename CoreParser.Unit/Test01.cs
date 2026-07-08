using Core;
using System;
using static Global.EasyObject;
using T = Global.EasyObject;
namespace Global.CoreParserTest;

[TestClass]
public class AssertCapabilitiesTest
{
    public AssertCapabilitiesTest()
    {
        LogRedirector = (s) => Console.WriteLine(s);
    }
    [TestMethod]
    public void Test901()
    {
        Pass(System.Reflection.MethodBase.GetCurrentMethod().Name);
        ShowDetail = true;
        JsoncHandler handler = new JsoncHandler(numberAsDecimal: true);
        var result = handler.ParseJson("{\"a\":111,\"b\":222}");
        T.Log(result);
        Pass(System.Reflection.MethodBase.GetCurrentMethod().Name);
    }
}
