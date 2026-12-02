POSMultiBodega_BD.mdf contiene las tablas y los datos.
POSMultiBodega_BD_log.ldf es el registro de transacciones. Copia ambos archivos junto con la solución con la aplicación cerrada.
La aplicación abre el MDF de esta carpeta mediante SQL Server Express LocalDB.
CrearBaseLocal.sql permite revisar o reponer el esquema desde una conexión al MDF en Visual Studio. El ZIP ya trae las 12 tablas creadas.
