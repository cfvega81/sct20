insert into cajas (fecha_registro_id, hora_registro, token, importe, concepto)
values (@fecha_registro_id, @hora_registro, (select token from sessions where user_id = 2 limit 1), @importe, @concepto);
select currval(pg_get_serial_sequence('cajas','caja_id'));
