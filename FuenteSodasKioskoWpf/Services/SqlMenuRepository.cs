using ControlzEx.Standard;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Utilities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>
/// Implementación de <see cref="IMenuRepository"/> sobre SQL Server.
/// Cada método consulta una tabla (una por cada JSON original). La UI no cambia:
/// solo se registra esta clase en lugar de JsonMenuRepository (ver App.xaml.cs).
/// </summary>
public class SqlMenuRepository : IMenuRepository
{
    private readonly string _connectionString;

    public SqlMenuRepository(string connectionString) => _connectionString = connectionString;

    private async Task<SqlConnection> AbrirAsync()
    {
        var con = new SqlConnection(_connectionString);
        try
        {
            await con.OpenAsync();
            return con;
        }
        catch (Exception ex)
        {
            con.Dispose();
            throw new DatosKioskoException(
                "No se pudo conectar a la base de datos SQL Server. Revisa la cadena de conexión " +
                "en appsettings.json y que la base 'FuenteSodas' exista. Detalle: " + ex.Message, ex);
        }
    }

    public async Task<Marca> ObtenerMarcaAsync()
    {
        return new Marca
        {
            NombreNegocio = "Fresh Market",
            TituloBienvenida = "¡Bienvenido!",
            SubtituloBienvenida = "Seleccione una opción para continuar",
            SloganPie = "¡Me encanta!",
            ColorPrimario = "#2E7D32",
            ColorPrimarioOscuro = "#1B5E20",
            ColorAcento = "#7CB342",
            ColorFondo = "#F4F6F4",
            ColorTextoSobrePrimario = "#FFFFFF",
            SegundosInactividadReinicio = 0,
            Logo = "CASALEYsinfondo.png"
        };
        //using var con = await AbrirAsync();
        //using var cmd = new SqlCommand(
        //    @"SELECT TOP 1 NombreNegocio, TituloBienvenida, SubtituloBienvenida, SloganPie,
        //             ColorPrimario, ColorPrimarioOscuro, ColorAcento, ColorFondo,
        //             ColorTextoSobrePrimario, SegundosInactividadReinicio
        //      FROM dbo.Marca", con);

        //using var r = await cmd.ExecuteReaderAsync();
        //if (await r.ReadAsync())
        //{
        //    return new Marca
        //    {
        //        NombreNegocio = "Fresh Market",
        //        TituloBienvenida = "¡Bienvenido!",
        //        SubtituloBienvenida = "Seleccione una opción para continuar",
        //        SloganPie = "¡Me encanta!",
        //        ColorPrimario = "#2E7D32",
        //        ColorPrimarioOscuro = "#1B5E20",
        //        ColorAcento = "#7CB342",
        //        ColorFondo = "#F4F6F4",
        //        ColorTextoSobrePrimario = "#FFFFFF",
        //        SegundosInactividadReinicio = 0
        //    }
        //    //return new Marca
        //    //{
        //    //    NombreNegocio = r.GetString(0),
        //    //    TituloBienvenida = r.GetString(1),
        //    //    SubtituloBienvenida = r.GetString(2),
        //    //    SloganPie = r.GetString(3),
        //    //    ColorPrimario = r.GetString(4),
        //    //    ColorPrimarioOscuro = r.GetString(5),
        //    //    ColorAcento = r.GetString(6),
        //    //    ColorFondo = r.GetString(7),
        //    //    ColorTextoSobrePrimario = r.GetString(8),
        //    //    SegundosInactividadReinicio = r.GetInt32(9)
        //    //};
        //}
        //return new Marca();
    }
    public async Task<Result<ObservableCollection<POSCodeMenuButton>>> GetCategoriesAndSubCategories(int Tipo, string MTrigger)
    {
        string message = "";
        List<POSCodeMenuButton> allButtons = new();
        try
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (var setCmd = new SqlCommand("SET ARITHABORT ON;", conn))
                {
                    await setCmd.ExecuteNonQueryAsync();
                }

                using (SqlCommand cmd = new SqlCommand("SP_OBTEN_MENUFUENTESODAS", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 20;
                    cmd.Parameters.Add(new SqlParameter("@Tipo", Tipo));
                    cmd.Parameters.Add(new SqlParameter("@Inicio", 1));
                    cmd.Parameters.Add(new SqlParameter("@Fin", 100));
                    cmd.Parameters.Add(new SqlParameter("@mtrigger", MTrigger));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", ""));

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (!reader.HasRows)
                            return Result<ObservableCollection<POSCodeMenuButton>>.Failure("No se encontraron registros.");

                        while (await reader.ReadAsync())
                        {
                            var menu = new POSCodeMenuButton
                            {
                                BDescripcion = reader["BDescripcion"]?.ToString(),
                                BTransKey = reader["BTransKey"]?.ToString()
                            };

                            allButtons.Add(menu);
                        }
                    }
                }
            }
            return Result<ObservableCollection<POSCodeMenuButton>>.Success(new ObservableCollection<POSCodeMenuButton>(allButtons));
        }
        catch (SqlException ex)
        {
            message = "Error al ejecutar la consulta.";
        }
        catch (TimeoutException)
        {
            message = "La consulta tardó demasiado en ejecutarse.";
        }
        catch (InvalidCastException ex)
        {
            message = "Error al convertir los datos de la base.";
        }
        catch (InvalidOperationException)
        {
            message = "Operación inválida al ejecutar la consulta.";
        }
        catch (Exception ex)
        {
            message = ex.Message;
        }

        return Result<ObservableCollection<POSCodeMenuButton>>.Failure(message);
    }
    public async Task<Result<ObservableCollection<Product>>> GetProducts(int Tipo, string MTrigger, CancellationToken cancellationToken = default)
    {
        string message = "";
        List<Product> allButtons = new();
        try
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync(cancellationToken);

                using (var setCmd = new SqlCommand("SET ARITHABORT ON;", conn))
                {
                    await setCmd.ExecuteNonQueryAsync(cancellationToken);
                }
                using (SqlCommand cmd = new SqlCommand(
                    "EXEC dbo.SP_OBTEN_MENUFUENTESODAS " +
                    "@Tipo, @Inicio, @Fin, @mtrigger, @descripcion WITH RECOMPILE", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 20;
                    cmd.Parameters.Add("@Tipo", SqlDbType.SmallInt).Value = Tipo;
                    cmd.Parameters.Add("@Inicio", SqlDbType.SmallInt).Value = 1;
                    cmd.Parameters.Add("@Fin", SqlDbType.SmallInt).Value = 100;
                    cmd.Parameters.Add("@mtrigger", SqlDbType.VarChar, 2).Value = MTrigger;
                    cmd.Parameters.Add("@descripcion", SqlDbType.VarChar, 30).Value = "";

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (!reader.HasRows)
                            return Result<ObservableCollection<Product>>.Failure("No se encontraron registros.");

                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var product = new Product
                            {
                                upc = reader["upc"]?.ToString() ?? string.Empty,
                                BDescripcion = reader["description"]?.ToString() ?? string.Empty,
                                normal_price = Convert.ToDecimal(reader["normal_price"]),
                                special = Convert.ToDecimal(reader["Special"]),
                                Special2 = (double)Convert.ToDecimal(reader["Special2"])
                            };

                            allButtons.Add(product);
                        }
                    }
                }
            }
            return Result<ObservableCollection<Product>>
                .Success(new ObservableCollection<Product>(allButtons));
        }
        catch (SqlException ex)
        {
            message = "Error al ejecutar la consulta.";
        }
        catch (TimeoutException)
        {
            message = "La consulta tardó demasiado en ejecutarse.";
        }
        catch (InvalidCastException ex)
        {
            message = "Error al convertir los datos de la base.";
        }
        catch (InvalidOperationException)
        {
            message = "Operación inválida al ejecutar la consulta.";
        }
        catch (Exception ex)
        {
            message = ex.Message;
        }

        return Result<ObservableCollection<Product>>.Failure(message);
    }
    public async Task<Result<MenuModifiersResponse>> GetMenuModifiers(string MTrigger)
    {
        string message = "";
        var headers = new List<POSMenuFuenteSodasCab>();
        var options = new List<POSMenuFuenteSodasDet>();

        try
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand(@"
                        SELECT * FROM tblPOSMenuFuenteSodasCab WHERE MTrigger=@MTrigger;
                        SELECT * FROM tblPOSMenuFuenteSodasDet WHERE MTrigger=@MTrigger;", conn))
                {
                    cmd.Parameters.AddWithValue("@MTrigger", MTrigger);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        //Headers
                        while (await reader.ReadAsync())
                        {
                            headers.Add(new POSMenuFuenteSodasCab
                            {
                                MTrigger = reader["MTrigger"].ToString(),
                                DescripcionMenu = reader["DescripcionMenu"].ToString(),
                                Index = Convert.ToInt32(reader["Index"]),
                                SeleccionItem = Convert.ToInt16(reader["SeleccionItem"]),
                                SeleccionMultiple = Convert.ToInt16(reader["SeleccionMultiple"]),
                                CapturaCantidad = Convert.ToInt16(reader["CapturaCantidad"]),
                                Modified = Convert.ToDateTime(reader["Modified"])
                            });
                        }

                        await reader.NextResultAsync();

                        //Opciones
                        while (await reader.ReadAsync())
                        {
                            options.Add(new POSMenuFuenteSodasDet
                            {
                                MTrigger = reader["MTrigger"].ToString(),
                                MenuCab = reader["MenuCab"].ToString(),
                                BDescripcion = reader["BDescripcion"].ToString(),
                                BIndex = Convert.ToInt32(reader["BIndex"]),
                                UPCCosto = reader["UPCCosto"].ToString(),
                                Modified = Convert.ToDateTime(reader["Modified"])
                            });
                        }
                    }
                }
            }
            return Result<MenuModifiersResponse>.Success(
                new MenuModifiersResponse
                {
                    Headers = headers,
                    Options = options
                });
        }
        catch (SqlException ex)
        {
            message = "Error al ejecutar la consulta.";
        }
        catch (TimeoutException)
        {
            message = "La consulta tardó demasiado en ejecutarse.";
        }
        catch (InvalidCastException ex)
        {
            message = "Error al convertir los datos de la base.";
        }
        catch (InvalidOperationException)
        {
            message = "Operación inválida al ejecutar la consulta.";
        }
        catch (Exception ex)
        {
            message = ex.Message;
        }

        return Result<MenuModifiersResponse>.Failure(message);
    }
}
