## [5.0.7] - 2026-12-15

- Align component and native build metadata with coordinated Dhole 7.9.5 recovery; preserve existing application behavior and require CI/staging before production promotion.

## [5.0.6] - 2026-12-15

- Validate three distinct Reports machine credentials before replacing production containers. Provision only absent keys in the protected production source under an exclusive host deployment lease; preserve existing values and reject reuse, invalid keys and concurrent edits. Verify Reports readiness and runtime mappings before Pricing redeploy. No Analytics changes are authorized for production.

## [5.0.5] - 2026-12-14

- Report real Redis consumer and enabled realtime outbox cycle outcomes, including failed events, through the shared worker readiness contract. Reuse native health checks without exposing network ports. CI/staging pending.

## [5.0.4] - 2026-12-13

- Align HTTP/1 and HTTP/2 request header limits with the bounded 128 KiB granular JWT budget used by Gateway and Auth. Retain all existing authorization, realtime and request body limits. CI/staging pending.

## [5.0.3] - 2026-12-13

- Use DholeSystem develop infrastructure for staging; validate three distinct shared Reports credentials before replacement and verify the recreated Reports API matches the running Pricing API without printing secrets. Retain deployment lease and exact images. CI and staging pending.

## [5.0.2] - 2026-12-13 (reconciliation candidate)

- Retain master exact-image artifact deployment, lease, worker runtime checks, and SLO telemetry. Remove unrelated branch deletion and preserve candidate operation-specific report credentials. CI and coordinated staging pending.

## [5.0.1] - 2026-12-13 (candidate)

- Align release metadata with coordinated Pricing client authorization candidate. Protected credentials, consumer audit, CI and staging still required.

## [5.0.0] - 2026-12-13 (candidate batch 95)

- Split internal template, quote-group and tabular generation into three machine capabilities with independent protected credentials; reject shared/default keys and mixed identities. Requires coordinated Pricing deployment and secret provisioning. CI/staging pending.

## [4.0.0] - 2026-12-13 (candidate batch 94)

- Require independent explicit authorization for authenticated tabular report generation; preserve the separate internal service-key contract. CI and staging pending.

## [3.0.0] - 2026-12-13 (breaking candidate batch 93)

- Require five independent content analytics read permissions instead of authentication alone. Explicit assignment required; preserve response payloads and analytics event processing. CI/staging pending.

## [2.1.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 38: add a dedicated Reports route inventory machine capability to the existing unreleased breaking 2.x candidate. Reject legacy, wildcard-only, conflicting subject, session and impersonation credentials. Coordinate Gateway rollout; preserve report templates, document generation, service-key contracts and realtime.

## [2.0.0] - 2026-12-12 (partial candidate; not deployable)

- Breaking candidate: 10 distinct report template and generation endpoint scopes; retain internal service-key contracts and other existing report endpoints. Auth and Web migration required, CI/staging pending.

## [1.8.6] - 2026-12-01

- Backport hosted exact-image builds, host lease, dedicated runner and SLO telemetry; remove automatic deletion of unrelated branches and per-deploy pruning. Preserve worker runtime verification and existing master business baseline.

## [1.8.5] - 2026-12-01

- Offload staging image build and existing predeploy tests to GitHub-hosted CI, verify exact commit artifacts and retain existing host lease and runtime validation. Candidate only; production unchanged.

## [1.8.4] - 2026-12-01

- Route staging/production jobs to dedicated runner pools, coordinate shared host deployment leases and remove per-deploy image pruning. Preserve health checks, migrations and runtime contracts.

## [1.8.3] - 2026-12-01

- Use persistent local base-image and BuildKit cache on automatic staging deployments; refresh upstream base images on manual runs. Build and validate both images before replacing the worker or API; retain ASP.NET runtime verification. Preserve existing health and migration checks, and record end-to-end 300-second SLO including runner queue when available.

## [1.8.2] - 2026-11-30

- PATCH: el índice MultiQUO usa el concepto y subtotal ALL IN de la proyección comercial de Pricing cuando corresponde, sin exponer el Ocean Freight individual ni recalcular divisas. CI y staging pendientes.

## [1.8.1] - 2026-11-17 (PDF: tiempo aproximado de tránsito)

- PATCH DH-20261117-QUOTE-TRANSIT-APPROX-196: los PDF de cotizaciones FCL/LCL individuales y MultiQUO indican «Tiempo aproximado de tránsito» y «38 días aprox.»; no cambian los días persistidos ni la lógica comercial.
- Migración idempotente de las plantillas almacenadas en PostgreSQL, manteniendo la personalización existente. «Por confirmar» permanece sin «aprox.» y se impiden sufijos duplicados.
- DholeReportsService 1.8.0 → 1.8.1; ecosistema 1.70.5 → 1.70.6. Integración en develop y master sujeta a CI/staging; sin autorización de despliegue a producción.

## [1.8.0] - 2026-11-16 (Inventario protegido para API Manager)

- MINOR DH-20261116-API-ROUTES-DEFAULTS-165: expone catálogo runtime de rutas por JWT con integrations.thirdparty.manage; no publica ni habilita operaciones externas.
- Conserva scopes, permisos, seguridad e inventario realtime; oculta endpoints internos y credenciales.

## [1.7.0] - 2026-11-14 (API Manager discovery)

- MINOR: rutas de Reports listadas mediante catálogo interno protegido por scope de integraciones.
- Global Dhole 1.56.0, sin alterar generación de PDF/Excel ni permisos.

# Changelog

## [1.6.0] - 2026-11-09 (NotificationsHub universal realtime pilot; candidate)

- MINOR: Retain existing service-owned domain mutation, REST permission and Outbox contracts while moving universal realtime fanout to NotificationsHub.
- Ecosystem candidate 1.14.0 / 16 Dhole repositories, release `rt-20261107-01` in isolated branch `feature/rt-notificationshub-20261109-01`.
- Staging deployment, operational audit and final integration remain pending. Production flags OFF.


## [1.5.6] - 2026-11-08 (Dhole realtime coordinated hardening)

- PATCH 1.13.15 ecosystem release alignment with F2/F6 AOF read-only checks and F10 branch-preservation fix. Service candidate unchanged; realtime flags OFF and gates F6–F10 not formally approved.



## [1.5.5] - 2026-11-08 (F9 review candidate)

- PATCH SemVer global 1.13.14 para excepción F3 en revisión de F9. Mantiene gates formales, flags OFF y prohibición de despliegue hasta verificar staging y durabilidad.



## [1.5.4] - 2026-11-08 (candidato F3)

- Sincronización PATCH de la versión global 1.13.13 correspondiente al ensayo WSS/Traefik de DholeApiGateway; sin nuevas modificaciones funcionales ni despliegue.



## [1.5.3] - 2026-11-08 (F6/F9 staging-audit candidate)

- Sincroniza Dhole Realtime `rt-20261107-01` a versión global `1.13.12` tras incorporar auditoría real de persistencia en staging. PATCH 1.5.2 → 1.5.3; no modifica rutas, eventos, datos, contratos REST ni flags. No se fusiona hasta completar gates formales.



## [1.5.2] - 2026-11-08 (F9 candidato, sin despliegue)

- CI principal de Reports ahora provee PostgreSQL 17 efímero y `REPORTS_F6_POSTGRES`, igual que la suite F6.09 ya validada. Se ejecuta el test transaccional real de plantilla y Outbox sin saltarlo ni modificar datos compartidos.
- Versionamiento PATCH 1.5.1 → 1.5.2; `ecosystemVersion=1.13.11` para el siguiente lote de candidato coordinado.



## [1.5.1] - 2026-11-08 (candidato F9, sin publicación)

- Sincroniza metadatos de versión global del batch Dhole Realtime `rt-20261107-01` a `1.13.10`; actualización PATCH independiente de DholeReportsService `1.5.0` → `1.5.1`. No cambia contratos REST, datos, lógica de negocio ni flags; requiere gates F0–F8 y CI de SHA final antes de merge.



## [1.5.0] - 2026-11-08 (candidato F6.09 no publicado)

- F6.09: los cambios de plantillas Reports generan invalidaciones mínimas de recursos en el Outbox transaccional PostgreSQL; migración EF aditiva con unicidad de EventId.
- Worker con reintentos publica a `dhole.reports.realtime.v1`, separado de generación PDF y flujos de analítica; no transmite HTML, diseños ni PDF. REST sigue autoritativo.
- Pruebas de seguridad y persistencia sobre PostgreSQL real, flags OFF por defecto. Componente 1.4.2 → 1.5.0, global candidato 1.13.0; sin deploy.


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

- Consolida SemVer por componente y despliegues automáticos a staging/producción por push.
- Sincroniza versión nativa y manifiesto del release global Dhole.


### Notas conservadas de master


- Actualiza versión SemVer del componente y metadatos del ecosistema Dhole 1.3.1.
- Garantiza despliegues por push en master/develop y preserva las comprobaciones CI.


## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
