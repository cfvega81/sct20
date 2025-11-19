# Socios

```mermaid
flowchart TB
 st1[Registrar cuota] --> c1{Audiencia, Cardinalidad, Seleccion}
 c1 -->|Concesiones,_,_| sr1[[Cuota por concesión]]
 c1 -->|Socios,Un Socio,_| sr2[[Cuota por socio]]
 c1 -->|Socios,Muchos Socio, Todos| sr3[[Cuota por todos los socios]]
 c1 -->|Socios,Muchos Socio, Seleccion| sr4[[Cuota por algunos socios]]
 sr1 --> st2[Establecer token]
 sr2 --> st2
 sr3 --> st2
 sr4 --> st2
 st2 --> st3[Guardar cuotas]
 st3 --> ste[Cuota Generada]
```
