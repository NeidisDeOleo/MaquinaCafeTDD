using System;
using System.Collections.Generic;

namespace MaquinaCafeApp
{
    /// <summary>
    /// Representa una bebida disponible en la máquina: su nombre, precio y stock.
    /// </summary>
    public record Bebida(string Nombre, int Precio, int Stock);

    /// <summary>
    /// Lógica de negocio de la Máquina de Café.
    /// Implementada siguiendo el ciclo TDD: Red -> Green -> Refactor.
    /// </summary>
    public class MaquinaCafe
    {
        private int _saldo;
        private readonly Dictionary<string, Bebida> _menu;

        public int Saldo => _saldo;

        public MaquinaCafe()
        {
            _menu = new Dictionary<string, Bebida>
            {
                ["Cafe"] = new Bebida("Cafe", 100, Stock: 10),
                ["Te"] = new Bebida("Te", 75, Stock: 10),
                ["Agua"] = new Bebida("Agua", 50, Stock: 10),
            };
        }

        /// <summary>
        /// TC-01: Inserta una moneda y acumula el saldo.
        /// </summary>
        public void InsertarMoneda(int monto) => _saldo += monto;

        /// <summary>
        /// TC-02, TC-03, TC-05, TC-08: Selecciona una bebida si hay saldo y stock suficientes.
        /// Descuenta el saldo y reduce el stock en una unidad si la operación es exitosa.
        /// </summary>
        public bool SeleccionarBebida(string nombre)
        {
            var bebida = ObtenerBebidaOLanzar(nombre);

            if (_saldo < bebida.Precio || bebida.Stock == 0)
                return false;

            _saldo -= bebida.Precio;
            _menu[nombre] = bebida with { Stock = bebida.Stock - 1 };
            return true;
        }

        private Bebida ObtenerBebidaOLanzar(string nombre)
            => _menu.TryGetValue(nombre, out var bebida)
                ? bebida
                : throw new ArgumentException($"La bebida '{nombre}' no existe en el menú.");

        /// <summary>
        /// TC-04: Devuelve el cambio (saldo restante) y reinicia el saldo a cero.
        /// </summary>
        public int ObtenerCambio()
        {
            var cambio = _saldo;
            _saldo = 0;
            return cambio;
        }

        /// <summary>
        /// TC-07: Devuelve las monedas insertadas, reiniciando el saldo a cero.
        /// </summary>
        public void DevolverMonedas() => _saldo = 0;

        /// <summary>
        /// TC-06: Retorna el menú completo de bebidas disponibles con su precio y stock.
        /// </summary>
        public Dictionary<string, Bebida> ObtenerMenu() => _menu;
    }
}