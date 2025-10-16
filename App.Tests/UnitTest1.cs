using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using App.Core;

namespace App.Tests;


public class CalculatorTeste
{
    private Calculator calc = null!;
    [SetUp]
    public void Setup()
    {
        calc = new Calculator();
    }
    [Test]
    public void Sum_DeveSomar2e3_Retorna5()
    {
        // Arrange 
        var a = 2;
        var b = 3;
        // Act 
        var result = calc.Sum(a, b);
        // Assert 
        Assert.That(result, Is.EqualTo(5));
    }
    [TestCase(1, 1, 2)]
    [TestCase(-2, 2, 0)]
    [TestCase(10, -3, 7)]
    public void Sum_VariosCenarios(int a, int b, int esperado)
    {
        var calc = new Calculator();
        var result = calc.Sum(a, b);
        Assert.That(result, Is.EqualTo(esperado));
    }
    public void Sub_VariosCenarios(int a, int b, int esperado)
    {
        var calc = new Calculator();
        var result = calc.Sub(a, b);
        Assert.That(result, Is.EqualTo(esperado));
    }
    public void Mul_VariosCenarios(int a, int b, int esperado)
    {
        var calc = new Calculator();
        var result = calc.Mul(a, b);
        Assert.That(result, Is.EqualTo(esperado));
    }
    public void Div_VariosCenarios(int a, int b, int esperado)
    {
        var calc = new Calculator();
        var result = calc.Div(a, b);
        Assert.That(result, Is.EqualTo(esperado));
    }
    // Teste específico para o cenário de divisão por zero
    [Test]
    public void Div_DivisaoPorZero_LancaExcecao()
    {
        // Assert.Throws verifica se uma exceção específica é lançada
        Assert.Throws<DivideByZeroException>(() => calc.Div(10, 0));
    }



}


