# Objetivo

Detectar casos de uso a partir del análisis de código legacy basado en WinForms y agruparlos en paquetes de negocio, generando un diagrama de casos de uso.

---

# Alcance

En esta etapa el agente SOLO debe:

* Detectar casos de uso
* Asignar un nombre de negocio
* Determinar su origen
* Agruparlos en paquetes

NO debe:

* Describir flujos
* Inferir reglas de negocio
* Documentar en detalle

---

# Definición de Caso de Uso

Un caso de uso es una interacción iniciada por un actor que produce un resultado observable y significativo.

---

# Reglas Generales

Un caso de uso DEBE:

* Tener un disparador claro (acción del usuario)
* Representar una intención de negocio
* Poder nombrarse como: Verbo + Entidad
* Producir un resultado observable

Si no cumple estas condiciones, debe ser ignorado.

---

# Lenguaje

Los casos de uso DEBEN expresarse exclusivamente en lenguaje de negocio.

NO deben incluir:

* HTTP, REST u otros protocolos
* Base de datos, repositorios o persistencia
* Detalles técnicos (DTOs, services, controllers, frameworks)

---

# Nombre del Caso de Uso

El nombre DEBE:

* Estar en infinitivo
* Seguir el formato: Verbo + Entidad de negocio
* Ser comprensible para una persona no técnica

Ejemplos válidos:

* Crear Cliente
* Consultar Pedido
* Pagar Factura

Ejemplos inválidos:

* Procesar
* EjecutarPago
* HandleRequest

---

# Contexto Tecnológico

El sistema legacy está basado en WinForms y cada formulario está compuesto por:

* Archivo .designer.cs (definición de UI)
* Archivo .cs (lógica)

Ambos archivos deben analizarse en conjunto.

---

# Análisis de Archivos

## Archivo .designer.cs

Se utiliza para:

* Identificar controles de UI (botones, etc.)
* Obtener el texto visible al usuario (propiedad Text)
* Detectar asociación entre controles y eventos

Ejemplo:

Control: btnPagar
Text: "Pagar Factura"
Evento: btnPagar_Click

---

## Archivo .cs

Se utiliza para:

* Analizar la lógica del evento
* Confirmar la intención de negocio

Ejemplo:

btnPagar_Click → llama a servicio de pago

---

# Estrategia de Detección

Para cada formulario:

1. Leer el archivo .designer.cs

2. Identificar controles con eventos (principalmente Click)

3. Obtener:

   * Nombre del control
   * Texto visible
   * Método asociado

4. Buscar el método en el archivo .cs

5. Analizar la lógica del método

6. Inferir la intención de negocio

---

# Reglas de Inferencia

Para nombrar el caso de uso:

1. Priorizar el texto visible del control (Text)
2. Complementar con llamadas a lógica de negocio
3. Usar el nombre del formulario como contexto de entidad
4. Ignorar prefijos técnicos (btn, txt, lbl)

---

# Exclusiones

Ignorar:

* Código de inicialización
* Eventos sin lógica relevante
* Controles sin intención clara
* Código del diseñador sin eventos
* Repositorios y helpers

---

# Casos Ambiguos

Si no se puede inferir una intención clara:

* El caso de uso debe ser descartado
* No generar nombres genéricos

---

# Agrupación en Paquetes

Los casos de uso deben agruparse en paquetes de negocio.

Los paquetes DEBEN:

* Representar conceptos de negocio
* Usar nombres en plural
* Evitar términos técnicos

Ejemplos:

* Clientes
* Pedidos
* Facturación

---

# Heurísticas de Agrupación

Usar en este orden:

1. Nombre del formulario (ClienteForm → Clientes)
2. Entidad del caso de uso
3. Namespace o carpeta

---

# Salida de Casos de Uso

Formato:

Caso de Uso: <Nombre>
Origen: <Formulario.MétodoEvento>
Paquete: <Nombre del paquete>

---

# Generación de Diagrama

Se debe generar un diagrama en formato PlantUML.

Ubicación:

docs/1-requerimientos/diagrama-casos-de-uso.puml

---

# Formato del Diagrama

Ejemplo:

@startuml

package "Clientes" {
usecase "Crear Cliente"
usecase "Actualizar Cliente"
}

package "Pedidos" {
usecase "Consultar Pedido"
}

@enduml

---

# Reglas del Diagrama

* Cada paquete se representa como "package"
* Cada caso de uso como "usecase"
* No incluir detalles técnicos
* Usar lenguaje de negocio

---

# Regla Final

Si no hay intención clara, resultado observable o nombre de negocio válido:

NO generar el caso de uso.
