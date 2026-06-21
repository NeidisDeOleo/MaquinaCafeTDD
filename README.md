\## Ciclo aplicado: Red → Green → Refactor



1\. \*\*RED\*\* — Se escribieron los 8 casos de prueba (TC-01 a TC-08) antes de implementar la clase

&#x20;  `MaquinaCafe`.

2\. \*\*GREEN\*\* — Se implementó `MaquinaCafe.cs` con el código mínimo necesario para que todas las

&#x20;  pruebas pasaran.

3\. \*\*REFACTOR\*\* — Se mejoró el diseño (documentación XML, codificación UTF-8 correcta) sin romper

&#x20;  ninguna prueba.

\## Casos de prueba



TC-01 | InsertarMoneda\_DebeAcumularSaldo | El saldo se acumula al insertar monedas |

| TC-02 | SeleccionarBebida\_SaldoSuficiente\_RetornaTrue | Con saldo suficiente, selección exitosa |

| TC-03 | SeleccionarBebida\_SaldoInsuficiente\_RetornaFalse | Saldo insuficiente, selección rechazada |

| TC-04 | ObtenerCambio\_DespuesDeDispensar\_RetornaCambioCorrecto | Cálculo correcto del cambio |

| TC-05 | SeleccionarBebida\_BebidaInexistente\_LanzaArgumentException | Bebida inexistente lanza excepción |

| TC-06 | ObtenerMenu\_RetornaTresBebidasConSusPrecios | El menú retorna 3 bebidas con precios |

| TC-07 | DevolverMonedas\_ReiniciaSaldoACero | Devolver monedas reinicia el saldo |

| TC-08 | SeleccionarBebida\_StockAgotado\_RetornaFalse | Sin stock, no se puede dispensar |



\## Cómo ejecutar



```bash

dotnet restore

dotnet build

dotnet test

dotnet run --project MaquinaCafe

```

