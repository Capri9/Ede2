using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using log4net;

using EDESUR___PROYECTO.Data;
using EDESUR___PROYECTO.Services;

namespace EDESUR___PROYECTO.UI
{
    public static class ConsoleUI
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ConsoleUI));
        private static string _cs;

        public static void SetConnectionString(string connectionString)
        {
            _cs = connectionString;
        }

        // =======================
        // Sign In
        // =======================
        public static Tuple<int, string, string> SignIn()
        {
            var authRepo = new AuthRepository(_cs);
            var authSvc = new AuthService(authRepo);

            while (true)
            {
                Header("EDESUR  •  Inicio de sesión");
                string username = Read("Usuario: ").Trim();
                string password = ReadPassword("Clave  : ");

                var res = authSvc.SignIn(username, password);
                if (res.Ok)
                {
                    Toast($"Bienvenido {res.Username} ({res.Rol})", ConsoleColor.Green);
                    Pause();
                    return Tuple.Create(res.UsuarioId, res.Username, res.Rol);
                }

                Toast(res.Error ?? "Credenciales inválidas.", ConsoleColor.Yellow);
                var again = Read("¿Intentar de nuevo? (S/N): ").Trim().ToUpperInvariant();
                if (again != "S") return null;
                Console.Clear();
            }
        }

        // =======================
        // Menú por rol
        // =======================
        public static void RunMenuAdmin(int usuarioId, string username)
        {
            while (true)
            {
                Console.Clear();
                Header($"EDESUR • ADMIN • {username}");
                MenuInline(
                    Tuple.Create("1", "Usuarios"),
                    Tuple.Create("2", "Consumo"),
                    Tuple.Create("3", "Facturas"),
                    Tuple.Create("4", "Pagos"),
                    Tuple.Create("5", "Reclamaciones"),
                    Tuple.Create("7", "Tarifas"),
                    Tuple.Create("0", "Salir")
                );
                var op = Read("\n>> ").Trim();

                if (op == "0") return;
                if (op == "1") MenuUsuarios(usuarioId);
                else if (op == "2") MenuConsumo(usuarioId);
                else if (op == "3") MenuFacturas(usuarioId);
                else if (op == "4") MenuPagos(usuarioId);
                else if (op == "5") MenuReclamaciones(usuarioId);
                else if (op == "7") MenuTarifas();
                else Toast("Opción inválida.", ConsoleColor.Yellow);
            }
        }

        public static void RunMenuUsuario(int usuarioId, string username)
        {
            while (true)
            {
                Console.Clear();
                Header($"EDESUR • USUARIO • {username}");
                MenuInline(
                    Tuple.Create("2", "Consumo"),
                    Tuple.Create("3", "Facturas"),
                    Tuple.Create("4", "Pagos"),
                    Tuple.Create("5", "Reclamaciones"),
                    Tuple.Create("0", "Salir")
                );
                var op = Read("\n>> ").Trim();

                if (op == "0") return;
                if (op == "2") MenuConsumo(usuarioId);
                else if (op == "3") MenuFacturas(usuarioId);
                else if (op == "4") MenuPagos(usuarioId);
                else if (op == "5") MenuReclamaciones(usuarioId);
                else Toast("Opción inválida.", ConsoleColor.Yellow);
            }
        }

        // =======================
        // Usuarios (ADMIN) — ahora con DTOs
        // =======================
        private static void MenuUsuarios(int usuarioIdSesion)
        {
            var repo = new UsuarioRepository(_cs);
            var svc = new UsuarioService(repo);

            while (true)
            {
                Console.Clear();
                Header("Usuarios");
                MenuInline(
                    Tuple.Create("1", "Crear usuario"),
                    Tuple.Create("2", "Listar usuarios"),
                    Tuple.Create("0", "Volver")
                );
                var op = Read("\n>> ").Trim();
                if (op == "0") return;

                if (op == "1")
                {
                    string nombres = Read("Nombres: ");
                    string apellidos = Read("Apellidos: ");
                    string tipoDoc = ReadEnumDefault("Tipo doc [CEDULA/RNC/PASAPORTE/OTRO] (DEF=OTRO): ",
                                  new string[] { "CEDULA", "RNC", "PASAPORTE", "OTRO" }, "OTRO");
                    string documento = Read("Documento: ");
                    string sexo = ReadEnumOptional("Sexo [M/F/OTRO] (ENTER=ninguno): ",
                                  new string[] { "M", "F", "OTRO" });
                    DateTime? fnac = ReadDateNullable("Fecha nacimiento (YYYY-MM-DD, ENTER=ninguna): ");
                    string email = ReadOptional("Email (opcional): ");
                    string tel = ReadOptional("Teléfono (opcional): ");
                    string dir = ReadOptional("Dirección (opcional): ");
                    string estado = ReadEnumDefault("Estado [ACTIVO/SUSPENDIDO/BAJA] (DEF=ACTIVO): ",
                                  new string[] { "ACTIVO", "SUSPENDIDO", "BAJA" }, "ACTIVO");

                    try
                    {
                        int nuevo = svc.Crear(nombres, apellidos, tipoDoc, documento, sexo, fnac, email, tel, dir, estado);
                        Toast("Usuario creado. ID=" + nuevo, ConsoleColor.Green);
                    }
                    catch (Exception ex)
                    {
                        Toast("Error: " + ex.Message, ConsoleColor.Red);
                        log.Error("Crear usuario", ex);
                    }
                    Pause();
                }
                else if (op == "2")
                {
                    string estado = ReadOptional("Estado (ENTER=todos): ");

                    try
                    {
                        List<UsuarioRow> lista = svc.Listar(estado);

                        if (lista.Count == 0)
                        {
                            Toast("Sin usuarios que mostrar.", ConsoleColor.Yellow);
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine("ID | Tipo | Documento | Nombre | Sexo | F.Nac | Estado");
                            Console.ResetColor();
                            Console.WriteLine(new string('-', 90));

                            foreach (var u in lista)
                            {
                                string fn = u.FechaNacimiento.HasValue ? u.FechaNacimiento.Value.ToString("yyyy-MM-dd") : "";
                                Console.WriteLine($"{u.UsuarioId} | {u.TipoDocumento} | {u.Documento} | {u.Nombres} {u.Apellidos} | {u.Sexo} | {fn} | {u.Estado}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Toast("Error listando usuarios: " + ex.Message, ConsoleColor.Red);
                        log.Error("Listar usuarios", ex);
                    }

                    Pause();
                }
                else Toast("Opción inválida.", ConsoleColor.Yellow);
            }
        }

        // =======================
        // Consumo (ambos roles)
        // =======================
        private static void MenuConsumo(int usuarioIdSesion)
        {
            var repo = new ConsumoRepository(_cs);
            var svc = new ConsumoService(repo);
            var tarifaSvc = new TarifaService(_cs); // sigue usando DataTable/DataSet en servicios de tarifas

            while (true)
            {
                Console.Clear();
                Header("Consumo");
                MenuInline(
                    Tuple.Create("1", "Registrar lectura"),
                    Tuple.Create("2", "Ver tarifas vigentes y detalle"),
                    Tuple.Create("0", "Volver")
                );
                var op = Read("\n>> ").Trim();
                if (op == "0") return;

                if (op == "1")
                {
                    int usuarioId = ReadInt("Usuario Id: ");
                    string periodo = ReadPeriodo("Período (YYYYMM): ");
                    string medidor = ReadOptional("Medidor (opcional): ");
                    int lecAnt = ReadInt("Lectura anterior: ");
                    int lecAct = ReadInt("Lectura actual: ");
                    DateTime fLect = ReadDate("Fecha de lectura (YYYY-MM-DD): ");
                    string obs = ReadOptional("Observación (opcional): ");

                    try
                    {
                        long cid = svc.RegistrarLectura(usuarioId, periodo, medidor, lecAnt, lecAct, fLect, obs);
                        Toast("Consumo registrado. ID=" + cid, ConsoleColor.Green);
                    }
                    catch (Exception ex)
                    {
                        Toast("Error: " + ex.Message, ConsoleColor.Red);
                        log.Error("Registrar lectura", ex);
                    }
                    Pause();
                }
                else if (op == "2")
                {
                    DateTime fecha = ReadDateNullable("Fecha de referencia (ENTER=hoy): ") ?? DateTime.Today;
                    var dt = tarifaSvc.ListarVigentes(null, fecha);
                    if (dt.Rows.Count == 0)
                    {
                        Toast("No hay tarifas vigentes para esa fecha.", ConsoleColor.Yellow);
                        Pause();
                        continue;
                    }

                    Table(dt, "TarifaId|Código|Desde|Hasta|Descripción", r =>
                    {
                        string hasta = (r["fecha_fin"] == DBNull.Value) ? "" : ((DateTime)r["fecha_fin"]).ToString("yyyy-MM-dd");
                        return $"{r["tarifa_id"]}|{r["codigo"]}|{((DateTime)r["fecha_ini"]).ToString("yyyy-MM-dd")}|{hasta}|{r["descripcion"]}";
                    });

                    int tid = ReadInt("Ver detalle de TarifaId (0=ninguno): ");
                    if (tid > 0)
                    {
                        try
                        {
                            var ds = tarifaSvc.GetDetalle(tid);
                            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                            {
                                Toast("No se encontró el detalle.", ConsoleColor.Yellow);
                            }
                            else
                            {
                                var h = ds.Tables[0].Rows[0];
                                BoxInfo("Tarifa",
                                    "ID: " + tid
                                    + "\nCódigo: " + h["codigo"]
                                    + "\nVigencia: " + ((DateTime)h["fecha_ini"]).ToString("yyyy-MM-dd")
                                    + " → " + ((h["fecha_fin"] == DBNull.Value) ? "" : ((DateTime)h["fecha_fin"]).ToString("yyyy-MM-dd"))
                                    + "\n" + h["descripcion"]);

                                Console.WriteLine("\nCargo Fijo (kWh):");
                                if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                                    Table(ds.Tables[1], "kWh Min|kWh Max|Monto", r =>
                                        $"{r["kwh_min"]}|{(r["kwh_max"] == DBNull.Value ? "∞" : r["kwh_max"])}|{((decimal)r["monto"]).ToString("0.00", CultureInfo.InvariantCulture)}");
                                else
                                    Console.WriteLine("(sin filas)");

                                Console.WriteLine("\nEnergía (bloques):");
                                if (ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0)
                                    Table(ds.Tables[2], "Desde|Hasta|RD$/kWh", r =>
                                        $"{r["bloque_min"]}|{(r["bloque_max"] == DBNull.Value ? "∞" : r["bloque_max"])}|{((decimal)r["precio_kwh"]).ToString("0.0000", CultureInfo.InvariantCulture)}");
                                else
                                    Console.WriteLine("(sin filas)");

                                Console.WriteLine("\nDemanda (si aplica):");
                                if (ds.Tables.Count > 3 && ds.Tables[3].Rows.Count > 0)
                                    Table(ds.Tables[3], "kW Min|kW Max|RD$/kW", r =>
                                        $"{r["kw_min"]}|{(r["kw_max"] == DBNull.Value ? "∞" : r["kw_max"])}|{((decimal)r["precio_kw"]).ToString("0.00", CultureInfo.InvariantCulture)}");
                                else
                                    Console.WriteLine("(sin filas)");
                            }
                        }
                        catch (Exception ex)
                        {
                            Toast("Error leyendo detalle: " + ex.Message, ConsoleColor.Red);
                            log.Error("Tarifas detalle", ex);
                        }
                        Pause();
                    }
                }
                else Toast("Opción inválida.", ConsoleColor.Yellow);
            }
        }

        // =======================
        // Facturas (ambos roles)
        // =======================
        private static void MenuFacturas(int usuarioIdSesion)
        {
            var repo = new FacturaRepository(_cs);
            var svc = new FacturaService(repo);

            while (true)
            {
                Console.Clear();
                Header("Facturas");
                MenuInline(
                    Tuple.Create("1", "Generar factura desde consumo"),
                    Tuple.Create("2", "Listar por usuario"),
                    Tuple.Create("0", "Volver")
                );
                var op = Read("\n>> ").Trim();
                if (op == "0") return;

                if (op == "1")
                {
                    int usuarioId = ReadInt("Usuario Id: ");
                    string periodo = ReadPeriodo("Período (YYYYMM): ");
                    string num = Read("Número factura (ej: F0001): ");
                    DateTime emi = ReadDate("Fecha emisión (YYYY-MM-DD): ");
                    int diasVenc = ReadIntDefault("Días vencimiento (DEF=15): ", 15);
                    decimal cfijo = ReadDecimal("Cargo fijo: ");
                    decimal pkwh = ReadDecimal("Precio kWh: ");
                    decimal impPct = ReadDecimal("Impuesto % (ej 0.18): ");

                    try
                    {
                        long fid = svc.GenerarDesdeConsumo(usuarioId, periodo, num, emi, diasVenc, cfijo, pkwh, impPct);
                        Toast("Factura generada. ID=" + fid, ConsoleColor.Green);
                    }
                    catch (Exception ex)
                    {
                        Toast("Error: " + ex.Message, ConsoleColor.Red);
                        log.Error("Generar factura", ex);
                    }
                    Pause();
                }
                else if (op == "2")
                {
                    int uid = ReadInt("Usuario Id: ");
                    var dt = svc.ListarPorUsuario(uid);
                    if (dt.Rows.Count == 0)
                    {
                        Toast("Sin facturas.", ConsoleColor.Yellow);
                    }
                    else
                    {
                        Table(dt, "FacturaId|Número|Emisión|Vence|Total|Estado", r =>
                            $"{r["factura_id"]}|{r["numero"]}|{((DateTime)r["fecha_emision"]).ToString("yyyy-MM-dd")}|{((DateTime)r["fecha_vencimiento"]).ToString("yyyy-MM-dd")}|{((decimal)r["total"]).ToString("0.00", CultureInfo.InvariantCulture)}|{r["estado"]}");
                    }
                    Pause();
                }
                else Toast("Opción inválida.", ConsoleColor.Yellow);
            }
        }

        // =======================
        // Pagos (ambos roles)
        // =======================
        private static void MenuPagos(int usuarioIdSesion)
        {
            var repo = new PagoRepository(_cs);
            var svc = new PagoService(repo);

            while (true)
            {
                Console.Clear();
                Header("Pagos");
                MenuInline(
                    Tuple.Create("1", "Registrar pago"),
                    Tuple.Create("0", "Volver")
                );
                var op = Read("\n>> ").Trim();
                if (op == "0") return;

                if (op == "1")
                {
                    long facturaId = ReadLong("Factura Id: ");
                    decimal monto = ReadDecimal("Monto: ");
                    string medio = Read("Medio [EFECTIVO/TARJETA/TRANSFERENCIA/WEB/CAJA]: ").Trim().ToUpperInvariant();
                    string referencia = ReadOptional("Referencia (opcional): ");
                    string obs = ReadOptional("Observación (opcional): ");

                    try
                    {
                        long pid = svc.Registrar(facturaId, monto, medio, referencia, obs);
                        Toast("Pago registrado. ID=" + pid, ConsoleColor.Green);
                    }
                    catch (Exception ex)
                    {
                        Toast("Error: " + ex.Message, ConsoleColor.Red);
                        log.Error("Registrar pago", ex);
                    }
                    Pause();
                }
                else Toast("Opción inválida.", ConsoleColor.Yellow);
            }
        }

        // =======================
        // Reclamaciones (ambos roles)
        // =======================
        private static void MenuReclamaciones(int usuarioIdSesion)
        {
            var repo = new ReclamacionRepository(_cs);
            var svc = new ReclamacionService(repo);

            while (true)
            {
                Console.Clear();
                Header("Reclamaciones");
                MenuInline(
                    Tuple.Create("1", "Abrir reclamación"),
                    Tuple.Create("0", "Volver")
                );
                var op = Read("\n>> ").Trim();
                if (op == "0") return;

                if (op == "1")
                {
                    int usuarioId = ReadInt("Usuario Id: ");
                    string tipo = ReadEnumDefault("Tipo [FACTURACION/AVERIA/SERVICIO/OTRO] (DEF=OTRO): ",
                                 new string[] { "FACTURACION", "AVERIA", "SERVICIO", "OTRO" }, "OTRO");
                    string canal = ReadEnumDefault("Canal [WEB/CALLCENTER/PRESENCIAL] (DEF=WEB): ",
                                 new string[] { "WEB", "CALLCENTER", "PRESENCIAL" }, "WEB");
                    string desc = Read("Descripción: ");
                    long? factId = ReadLongNullable("Factura Id (ENTER=ninguna): ");

                    try
                    {
                        long rid = svc.Abrir(usuarioId, tipo, canal, desc, factId);
                        Toast("Reclamación abierta. ID=" + rid, ConsoleColor.Green);
                    }
                    catch (Exception ex)
                    {
                        Toast("Error: " + ex.Message, ConsoleColor.Red);
                        log.Error("Abrir reclamación", ex);
                    }
                    Pause();
                }
                else Toast("Opción inválida.", ConsoleColor.Yellow);
            }
        }

        // =======================
        // Tarifas (ADMIN o desde Consumo->Ver)
        // =======================
        private static void MenuTarifas()
        {
            var svc = new TarifaService(_cs);
            while (true)
            {
                Console.Clear();
                Header("Tarifas");
                MenuInline(
                    Tuple.Create("1", "Listar vigentes y ver detalle"),
                    Tuple.Create("0", "Volver")
                );
                var op = Read("\n>> ").Trim();
                if (op == "0") return;

                if (op == "1")
                {
                    DateTime fecha = ReadDateNullable("Fecha de referencia (ENTER=hoy): ") ?? DateTime.Today;
                    var dt = svc.ListarVigentes(null, fecha);
                    if (dt.Rows.Count == 0)
                    {
                        Toast("No hay tarifas vigentes para esa fecha.", ConsoleColor.Yellow);
                        Pause();
                        continue;
                    }
                    Table(dt, "TarifaId|Código|Desde|Hasta|Descripción", r =>
                    {
                        string hasta = (r["fecha_fin"] == DBNull.Value) ? "" : ((DateTime)r["fecha_fin"]).ToString("yyyy-MM-dd");
                        return $"{r["tarifa_id"]}|{r["codigo"]}|{((DateTime)r["fecha_ini"]).ToString("yyyy-MM-dd")}|{hasta}|{r["descripcion"]}";
                    });

                    int tid = ReadInt("Ver detalle de TarifaId (0=ninguno): ");
                    if (tid > 0)
                    {
                        try
                        {
                            var ds = svc.GetDetalle(tid);
                            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                            {
                                Toast("No se encontró el detalle.", ConsoleColor.Yellow);
                            }
                            else
                            {
                                var h = ds.Tables[0].Rows[0];
                                BoxInfo("Tarifa",
                                    "ID: " + tid
                                    + "\nCódigo: " + h["codigo"]
                                    + "\nVigencia: " + ((DateTime)h["fecha_ini"]).ToString("yyyy-MM-dd")
                                    + " → " + ((h["fecha_fin"] == DBNull.Value) ? "" : ((DateTime)h["fecha_fin"]).ToString("yyyy-MM-dd"))
                                    + "\n" + h["descripcion"]);

                                Console.WriteLine("\nCargo Fijo (kWh):");
                                if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                                    Table(ds.Tables[1], "kWh Min|kWh Max|Monto", r =>
                                        $"{r["kwh_min"]}|{(r["kwh_max"] == DBNull.Value ? "∞" : r["kwh_max"])}|{((decimal)r["monto"]).ToString("0.00", CultureInfo.InvariantCulture)}");
                                else
                                    Console.WriteLine("(sin filas)");

                                Console.WriteLine("\nEnergía (bloques):");
                                if (ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0)
                                    Table(ds.Tables[2], "Desde|Hasta|RD$/kWh", r =>
                                        $"{r["bloque_min"]}|{(r["bloque_max"] == DBNull.Value ? "∞" : r["bloque_max"])}|{((decimal)r["precio_kwh"]).ToString("0.0000", CultureInfo.InvariantCulture)}");
                                else
                                    Console.WriteLine("(sin filas)");

                                Console.WriteLine("\nDemanda (si aplica):");
                                if (ds.Tables.Count > 3 && ds.Tables[3].Rows.Count > 0)
                                    Table(ds.Tables[3], "kW Min|kW Max|RD$/kW", r =>
                                        $"{r["kw_min"]}|{(r["kw_max"] == DBNull.Value ? "∞" : r["kw_max"])}|{((decimal)r["precio_kw"]).ToString("0.00", CultureInfo.InvariantCulture)}");
                                else
                                    Console.WriteLine("(sin filas)");
                            }
                        }
                        catch (Exception ex)
                        {
                            Toast("Error leyendo detalle: " + ex.Message, ConsoleColor.Red);
                            log.Error("Tarifas detalle", ex);
                        }
                        Pause();
                    }
                }
                else Toast("Opción inválida.", ConsoleColor.Yellow);
            }
        }

        // =======================
        // Helpers UI
        // =======================
        private static void Header(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('═', title.Length + 8));
            Console.WriteLine("   " + title + "   ");
            Console.WriteLine(new string('═', title.Length + 8));
            Console.ResetColor();
        }

        private static void MenuInline(params Tuple<string, string>[] items)
        {
            foreach (var it in items)
                Console.WriteLine($" {it.Item1}) {it.Item2}");
        }

        private static void Toast(string msg, ConsoleColor color)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ForegroundColor = old;
        }

        private static void BoxInfo(string title, string content)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("┌─ " + title);
            foreach (var line in content.Split('\n'))
                Console.WriteLine("│ " + line);
            Console.WriteLine("└" + new string('─', Math.Max(1, title.Length)));
            Console.ResetColor();
        }

        private static string Read(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        private static string ReadOptional(string prompt)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        private static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string s = "";
            while (true)
            {
                var k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.Enter) break;
                if (k.Key == ConsoleKey.Backspace)
                {
                    if (s.Length > 0) { s = s.Substring(0, s.Length - 1); Console.Write("\b \b"); }
                }
                else if (!char.IsControl(k.KeyChar))
                {
                    s += k.KeyChar;
                    Console.Write("*");
                }
            }
            Console.WriteLine();
            return s;
        }

        private static void Pause()
        {
            Console.WriteLine("\nPresiona ENTER para continuar...");
            Console.ReadLine();
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                int v;
                if (int.TryParse(s, out v)) return v;
                Toast("Ingresa un entero válido.", ConsoleColor.Yellow);
            }
        }

        private static int ReadIntDefault(string prompt, int def)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) return def;
                int v;
                if (int.TryParse(s, out v)) return v;
                Toast("Ingresa un entero válido.", ConsoleColor.Yellow);
            }
        }

        private static long ReadLong(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                long v;
                if (long.TryParse(s, out v)) return v;
                Toast("Ingresa un entero largo válido.", ConsoleColor.Yellow);
            }
        }

        private static long? ReadLongNullable(string prompt)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return null;
            long v;
            if (long.TryParse(s, out v)) return v;
            Toast("Ingresa un entero largo válido.", ConsoleColor.Yellow);
            return null;
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                decimal v;
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
                if (decimal.TryParse(s, out v)) return v;
                Toast("Ingresa un decimal válido (ej: 123.45).", ConsoleColor.Yellow);
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                DateTime d;
                if (DateTime.TryParse(s, out d)) return d;
                Toast("Fecha inválida (usa YYYY-MM-DD).", ConsoleColor.Yellow);
            }
        }

        private static DateTime? ReadDateNullable(string prompt)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return null;
            DateTime d;
            if (DateTime.TryParse(s, out d)) return d;
            Toast("Fecha inválida (usa YYYY-MM-DD).", ConsoleColor.Yellow);
            return null;
        }

        private static string ReadPeriodo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var p = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(p) && p.Length == 6) return p.Trim();
                Toast("Formato período inválido. Usa YYYYMM.", ConsoleColor.Yellow);
            }
        }

        private static string ReadEnumDefault(string prompt, string[] options, string def)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return def;
            s = s.Trim().ToUpperInvariant();
            foreach (var o in options) if (o == s) return s;
            Toast("Valor inválido. Opciones: " + string.Join("/", options) + ". Se usa " + def + ".", ConsoleColor.Yellow);
            return def;
        }

        private static string ReadEnumOptional(string prompt, string[] options)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return null;
            s = s.Trim().ToUpperInvariant();
            foreach (var o in options) if (o == s) return s;
            Toast("Valor inválido. Opciones: " + string.Join("/", options) + ".", ConsoleColor.Yellow);
            return null;
        }

        private static void Table(DataTable dt, string header, Func<DataRow, string> line)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(header);
            Console.ResetColor();
            Console.WriteLine(new string('-', Math.Max(8, header.Length)));

            foreach (DataRow r in dt.Rows)
            {
                Console.WriteLine(line(r));
            }
        }
    }
}
