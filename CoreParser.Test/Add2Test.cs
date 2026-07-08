using Core;
using Global;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using static Global.EasyObjectClassic;

// ReSharper disable once CheckNamespace
namespace Test;

public class Add2Test
{
    [SetUp]
    public void Setup()
    {
        Echo("Setup() called");
    }

    [Test]
    public void Test01()
    {
        //Assert.That(CoreParser.Add2(111, 222), Is.EqualTo(333));
        //Assert.That(e.Value.Cast<string>(), Is.EqualTo("AAA"));
        //string ss = e.Value.Dynamic;
        //Assert.That(ss, Is.EqualTo("AAA"));
        //Assert.That((string)(e.Value.Dynamic), Is.EqualTo("AAA"));
        JsoncHandler handler = new JsoncHandler(numberAsDecimal: true);
        var result = handler.ParseJson("{\"a\":111,\"b\":222}");
        Log(result);
    }
}