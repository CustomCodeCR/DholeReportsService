## [5.0.6] - 2026-12-15

- Validate three distinct Reports machine credentials before replacing production containers. Provision only absent keys in the protected production source under an exclusive host deployment lease; preserve existing values and reject reuse, invalid keys and concurrent edits. Verify Reports readiness and runtime mappings before Pricing redeploy. No Analytics changes are authorized for production. Preserve existing public Reports human scope rules until Auth/Gateway are promoted; only machine credentials change, together with previously staged realtime readiness.

## [1.8.6] - 2026-12-01

- Backport hosted exact-image builds, host lease, dedicated runner and SLO telemetry; remove automatic deletion of unrelated branches and per-deploy pruning. Preserve worker runtime verification and existing master business baseline.

# Changelog

## [1.8.2] - 2026-11-30

- PATCH: el índice MultiQUO usa el concepto y subtotal ALL IN de la proyección comercial de Pricing cuando corresponde, sin exponer el Ocean Freight individual ni recalcular divisas. CI y staging pendientes.

## [1.8.1] - 2026-11-17 (PDF: tiempo aproximado de tránsito)

- PATCH DH-20261117-QUOTE-TRANSIT-APPROX-196: backport de la corrección de Reports desde develop a master, sin incorporar otras funcionalidades no promovidas de develop.
- Los PDF FCL/LCL, individuales y MultiQUO, indican «Tiempo aproximado de tránsito» y «38 días aprox.»; se conserva «Por confirmar» y los días en el modelo de datos.
- Migra las plantillas PostgreSQL de forma idempotente, con pruebas de regresión. Versión alineada con develop (1.8.1) y ecosistema 1.70.6; master previo 1.4.2.
- CI/staging obligatorios y despliegue a producción no autorizado.


## [1.4.2] - 2026-11-07

- Rediseña el índice PDF con tarjetas por subQUO, rutas, naviera, Ocean Freight y enlaces al detalle; agrega validaciones HTML.
- Release DH-20261107-MULTIQUO-VALUE-INDEX-027. Merge coordinado a develop y master sujeto a CI y staging.

## [1.4.1] - 2026-11-07 (pendiente de CI/staging)

- Evita mostrar directivas de plantilla sin procesar en el PDF e integra el renderizador de cotización agrupada.
- Release DH-20261107-MULTIQUO-PERSISTED-PDF-026; sin autorización de despliegue a producción.

## [1.4.0] - 2026-11-06 (en desarrollo)

- Habilita el renderizador interno para un único documento PDF con índice navegable de sub-QUO, ruta, naviera y OF, manteniendo la plantilla HTML original de cada alternativa.
- Añade pruebas de enlaces, 30 opciones, escaping e integridad del documento; pendiente la integración completa con el grupo persistido de Pricing.
- Release coordinado DH-20261106-MULTI-QUO-018; no desplegado.


## [1.3.0] - 2026-11-06

- Muestra ruta y comentarios de la naviera, cuando se proporcionan, inmediatamente debajo del tiempo de tránsito en el PDF.
- Migra de forma idempotente las plantillas FCL y LCL activas almacenadas en PostgreSQL.
- Release DH-20261106-CARRIER-ROUTE-COMMENTS-017, Dhole 1.4.0.

## [1.2.1] - 2026-11-05

- Actualiza versión SemVer del componente y metadatos del ecosistema Dhole 1.3.1.
- Garantiza despliegues por push en master/develop y preserva las comprobaciones CI.

## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
