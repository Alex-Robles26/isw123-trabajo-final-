# 💈 Peluquería El Cojo - Sistema de Gestión

## 👤 Información del Estudiante
- **Nombre:** [Escribe tu nombre completo aquí]
- **Matrícula:** [Escribe tu matrícula aquí]
- **Asignatura:** ISW-123 Programación Media
- **Profesor:** Ing. Ivan Zorrilla

## 📝 Descripción
Sistema de gestión completo desarrollado en C# (Windows Forms) para la administración de la "Peluquería El Cojo". El sistema permite gestionar clientes, empleados (barberos), servicios, inventario de productos y un módulo de facturación automatizado, aplicando rigurosamente los principios avanzados de Programación Orientada a Objetos (POO).

## ⚙️ Conceptos de la Unidad 3 Implementados (C# 7.3)
Este proyecto cumple con los 15 puntos de requerimientos técnicos exigidos:

- ✅ **Encapsulación:** Implementada en los modelos base con validación de datos en los bloques `set` de las propiedades.
- ✅ **Herencia:** Uso de la clase base abstracta `Servicio` con sus respectivas clases derivadas (`CorteNormal`, `Degradado`, `Afeitado`, `CorteCejas`).
- ✅ **Polimorfismo:** Cálculo dinámico de precios y generación de líneas de recibo a través de colecciones polimórficas en la facturación.
- ✅ **Interfaces Propias:** Creación e implementación de la interfaz `IFacturable`.
- ✅ **IComparable<T>:** Implementado en el modelo `Empleado` para generar el ranking mensual de ventas de los barberos.
- ✅ **IEquatable<T>:** Implementado en `Producto` para detectar códigos duplicados en el inventario de forma nativa.
- ✅ **ICloneable:** Implementado en `Producto` para permitir la duplicación rápida de registros en memoria.
- ✅ **Atributos Personalizados:** Desarrollo de los atributos `[Requerido]`, `[Rango]` y `[TelefonoDominicano]`.
- ✅ **Reflection:** Construcción de la clase `Validador` que lee los atributos en tiempo de ejecución para validar cualquier modelo dinámicamente.
- ✅ **Genéricos:** Uso extensivo de `List<T>` y desarrollo de métodos genéricos en la clase `GeneradorReportes`.
- ✅ **Strings y StringBuilder:** Utilizado en el backend para la generación eficiente del ticket de facturación (calculando ITBIS y descuentos) y reportes en texto.
