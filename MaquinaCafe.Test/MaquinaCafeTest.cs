using NUnit.Framework;
using System;
using MaquinaCafeApp;

namespace MaquinaCafeApp.Tests
{
    [TestFixture]
    public class MaquinaCafeTests
    {
        private MaquinaCafe _maquina;

        [SetUp]
        public void Inicializar() => _maquina = new MaquinaCafe();

        // TC-01: Insertar monedas
        [Test]
        public void InsertarMoneda_DebeAcumularSaldo()
        {
            _maquina.InsertarMoneda(25);
            Assert.AreEqual(25, _maquina.Saldo);
        }

        // TC-02: Seleccionar bebida con saldo suficiente
        [Test]
        public void SeleccionarBebida_SaldoSuficiente_RetornaTrue()
        {
            _maquina.InsertarMoneda(100);
            var resultado = _maquina.SeleccionarBebida("Cafe");
            Assert.IsTrue(resultado);
        }

        // TC-03: Saldo insuficiente
        [Test]
        public void SeleccionarBebida_SaldoInsuficiente_RetornaFalse()
        {
            _maquina.InsertarMoneda(50);
            var resultado = _maquina.SeleccionarBebida("Cafe");
            Assert.IsFalse(resultado);
        }

        // TC-04: Devolver cambio
        [Test]
        public void ObtenerCambio_DespuesDeDispensar_RetornaCambioCorrecto()
        {
            _maquina.InsertarMoneda(150);
            _maquina.SeleccionarBebida("Cafe");
            var cambio = _maquina.ObtenerCambio();
            Assert.AreEqual(50, cambio);
        }

        // TC-05: Bebida no disponible
        [Test]
        public void SeleccionarBebida_BebidaInexistente_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _maquina.SeleccionarBebida("Jugo"));
        }

        // TC-06: Menú de bebidas
        [Test]
        public void ObtenerMenu_RetornaTresBebidasConSusPrecios()
        {
            var menu = _maquina.ObtenerMenu();
            Assert.AreEqual(3, menu.Count);
            Assert.AreEqual(100, menu["Cafe"].Precio);
            Assert.AreEqual(75, menu["Te"].Precio);
            Assert.AreEqual(50, menu["Agua"].Precio);
        }

        // TC-07: Devolver monedas
        [Test]
        public void DevolverMonedas_ReiniciaSaldoACero()
        {
            _maquina.InsertarMoneda(100);
            _maquina.DevolverMonedas();
            Assert.AreEqual(0, _maquina.Saldo);
        }

        // TC-08: Stock agotado
        [Test]
        public void SeleccionarBebida_StockAgotado_RetornaFalse()
        {
            for (int i = 0; i < 10; i++)
            {
                _maquina.InsertarMoneda(100);
                _maquina.SeleccionarBebida("Cafe");
            }
            _maquina.InsertarMoneda(100);
            var resultado = _maquina.SeleccionarBebida("Cafe");
            Assert.IsFalse(resultado);
        }

        // Caso adicional: saldo exacto
        [Test]
        public void SeleccionarBebida_SaldoExacto_DescuentaSaldo()
        {
            _maquina.InsertarMoneda(100);
            var resultado = _maquina.SeleccionarBebida("Cafe");
            Assert.IsTrue(resultado);
            Assert.AreEqual(0, _maquina.Saldo);
        }
    }
}
