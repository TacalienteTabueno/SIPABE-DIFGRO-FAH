using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SIPABE_DIFGRO_FAH
{
    

    public partial class FormAgregarApoyoBeneficiario : Form
    {
        
        BeneficiarioItem beneficiario;

        public FormAgregarApoyoBeneficiario(/*object[] datosBeneficiario*/ BeneficiarioItem beneficiario)
        {
            InitializeComponent();
            btnRegresarMenu.Text = "BACK TO MENU";
            this.beneficiario = beneficiario;
            obtenerEstadoCivil();                   obtenerVulnerabilidad();
            obtenerIndigena();                      obtenerAfrodescendiente();
            obtenerDiscapacidad();                  obtenerMigrante();
            obtenerTipoDiscapacidad();



            rellenarCampos(); //Este método está incompleto
            
        }

        public void rellenarCampos()
        {
            //Campos de la curp
            txtCurp.Text = beneficiario.id_curp_beneficiario;
            txtNombres.Text = beneficiario.nombre_beneficiario;
            txtApellidoPaterno.Text = beneficiario.primer_apellido_beneficiario;
            txtApellidoMaterno.Text = beneficiario.segundo_apellido_beneficiario;
            txtFechaNacimiento.Text = beneficiario.fecha_nacimiento.HasValue ? beneficiario.fecha_nacimiento.Value.ToString("dd/MM/yyyy") : string.Empty;
            txtEntidadNacimiento.Text = beneficiario.nom_ent_fed_nac;
            txtEntidadRegistro.Text = beneficiario.cve_ent_fed_reg;
            txtSexo.Text = beneficiario.sexo;

            //Campos de la persona
            if (!string.IsNullOrWhiteSpace(beneficiario.cve_civil))
            {
                comboEstadoCivil.SelectedValue = beneficiario.cve_civil.Trim(); // quita espacios si en SQL Server es char(n)
            }
            else
            {
                comboEstadoCivil.SelectedIndex = 0; // vuelve a "Seleccione..."
            }

            string vulnerabilidadBuscada = beneficiario.vulnerabilidad?.Trim() ?? string.Empty;
            comboVulnerabilidad.SelectedIndex = 0; // "-- Seleccione --" por defecto

            if (!string.IsNullOrWhiteSpace(vulnerabilidadBuscada))
            {
                for (int i = 0; i < comboVulnerabilidad.Items.Count; i++)
                {
                    if (comboVulnerabilidad.Items[i] is VulnerabilidadItem item &&
                        string.Equals(item.Descripcion?.Trim(), vulnerabilidadBuscada, StringComparison.OrdinalIgnoreCase))
                    {
                        comboVulnerabilidad.SelectedIndex = i;
                        break;
                    }
                }
            }

            string indigenaBuscado = beneficiario.indigena?.Trim() ?? string.Empty;
            comboIndigena.SelectedIndex = 0; // vuelve a "-- Seleccione --"

            if (!string.IsNullOrWhiteSpace(indigenaBuscado))
            {
                for (int i = 0; i < comboIndigena.Items.Count; i++)
                {
                    if (comboIndigena.Items[i] is IndigenaItem item &&
                        string.Equals(item.Clave?.Trim(), indigenaBuscado, StringComparison.OrdinalIgnoreCase))
                    {
                        comboIndigena.SelectedIndex = i;
                        break;
                    }
                }
            }

            string migranteBuscado = beneficiario.migrante?.Trim() ?? string.Empty;
            comboMigrante.SelectedIndex = 0; // vuelve a "-- Seleccione --"

            if (!string.IsNullOrWhiteSpace(migranteBuscado))
            {
                for (int i = 0; i < comboMigrante.Items.Count; i++)
                {
                    if (comboMigrante.Items[i] is MigranteItem item &&
                        string.Equals(item.Clave?.Trim(), migranteBuscado, StringComparison.OrdinalIgnoreCase))
                    {
                        comboMigrante.SelectedIndex = i;
                        break;
                    }
                }
            }

            string discapacidadBuscado = beneficiario.discapacidad?.Trim() ?? string.Empty;
            comboDiscapacidad.SelectedIndex = 0; // vuelve a "-- Seleccione --"

            if (!string.IsNullOrWhiteSpace(discapacidadBuscado))
            {
                for (int i = 0; i < comboDiscapacidad.Items.Count; i++)
                {
                    if (comboDiscapacidad.Items[i] is DiscapacidadItem item &&
                        string.Equals(item.Clave?.Trim(), discapacidadBuscado, StringComparison.OrdinalIgnoreCase))
                    {
                        comboDiscapacidad.SelectedIndex = i;
                        break;
                    }
                }
            }

            bool tieneDiscapacidad = string.Equals(beneficiario.discapacidad?.Trim(), "SI", StringComparison.OrdinalIgnoreCase);

            if (!tieneDiscapacidad)
            {
                comboTipoDiscapacidad.DataSource = null;
                comboTipoDiscapacidad.Items.Clear();
                comboTipoDiscapacidad.SelectedIndex = -1;
                comboTipoDiscapacidad.Enabled = false;
                return;
            }

            // Si sí tiene discapacidad, asegúrate de que esté cargado y habilitado
            if (!comboTipoDiscapacidad.Enabled || comboTipoDiscapacidad.Items.Count == 0)
            {
                comboTipoDiscapacidad.Enabled = true;
                obtenerTipoDiscapacidad();
            }

            if (comboTipoDiscapacidad.Items.Count > 0)
            {
                comboTipoDiscapacidad.SelectedIndex = 0; // vuelve a "-- Seleccione --"
            }

            string tipoDiscapacidadBuscado = beneficiario.tipo_discapacidad?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(tipoDiscapacidadBuscado))
            {
                for (int i = 0; i < comboTipoDiscapacidad.Items.Count; i++)
                {
                    if (comboTipoDiscapacidad.Items[i] is TipoDiscapacidadItem item &&
                        string.Equals(item.Descripcion?.Trim(), tipoDiscapacidadBuscado, StringComparison.OrdinalIgnoreCase))
                    {
                        comboTipoDiscapacidad.SelectedIndex = i;
                        break;
                    }
                }
            }

            string afroBuscado = beneficiario.afrodescendiente?.Trim() ?? string.Empty;
            comboAfrodescendiente.SelectedIndex = 0; // vuelve a "Seleccione..."

            if (!string.IsNullOrWhiteSpace(afroBuscado))
            {
                for (int i = 0; i < comboAfrodescendiente.Items.Count; i++)
                {
                    if (comboAfrodescendiente.Items[i] is AfrodescendienteItem item &&
                        (string.Equals(item.Clave?.Trim(), afroBuscado, StringComparison.OrdinalIgnoreCase)
                         /*string.Equals(item.Descripcion?.Trim(), afroBuscado, StringComparison.OrdinalIgnoreCase))*/))
                    {
                        comboAfrodescendiente.SelectedIndex = i;
                        break;
                    }
                }
            }


        }

        private void btnRegresarMenu_Click(object sender, EventArgs e)
        {
            MenuPrincipalForm principalForm = new MenuPrincipalForm();
            principalForm.Show();
            this.Dispose();
        }
            
        public void obtenerEstadoCivil()
        {
            using (SqlConnection conn = new SqlConnection(LoginForm.CadenaDeConexionGlobal))
            {
                String query = "SELECT cve_estado_civil, estado_civil FROM Cat_Estado_Civil";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Crear lista
                            List<EstadoCivilItem> listaEstados = new List<EstadoCivilItem>();

                            // Agregar elemento por defecto
                            listaEstados.Add(new EstadoCivilItem { Clave = "", Descripcion = "-- Seleccione --" });

                            // Recorrer y agregar a la lista
                            while (reader.Read())
                            {
                                listaEstados.Add(new EstadoCivilItem
                                {
                                    Clave = reader["cve_estado_civil"].ToString(),
                                    Descripcion = reader["estado_civil"].ToString()
                                });
                            }

                            // Asignar al ComboBox
                            comboEstadoCivil.DataSource = null; // Limpiar
                            comboEstadoCivil.DataSource = listaEstados;
                            comboEstadoCivil.DisplayMember = "Descripcion";
                            comboEstadoCivil.ValueMember = "Clave";

                            // Seleccionar el primero
                            if (comboEstadoCivil.Items.Count > 0)
                            {
                                comboEstadoCivil.SelectedIndex = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar estados civiles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void obtenerVulnerabilidad()
        {
            using (SqlConnection conn = new SqlConnection(LoginForm.CadenaDeConexionGlobal))
            {
                String query = "SELECT Tipo_Vulnerabilidad FROM Cat_Vulnerabilidad";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<VulnerabilidadItem> listaVulnerabilidades = new List<VulnerabilidadItem>();

                            // Agregar elemento por defecto
                            listaVulnerabilidades.Add(new VulnerabilidadItem { Descripcion = "-- Seleccione --" });

                            // Recorrer y agregar a la lista
                            while (reader.Read())
                            {
                                listaVulnerabilidades.Add(new VulnerabilidadItem
                                {
                                    Descripcion = reader["Tipo_Vulnerabilidad"].ToString()
                                });
                            }

                            // Asignar al ComboBox
                            comboVulnerabilidad.DataSource = null;
                            comboVulnerabilidad.DataSource = listaVulnerabilidades;
                            comboVulnerabilidad.DisplayMember = "Descripcion";
                            // ⚠️ NO uses ValueMember porque no hay clave

                            if (comboVulnerabilidad.Items.Count > 0)
                            {
                                comboVulnerabilidad.SelectedIndex = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar vulnerabilidades: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void obtenerIndigena()
        {
            using (SqlConnection conn = new SqlConnection(LoginForm.CadenaDeConexionGlobal))
            {
                String query = "SELECT Id_Indigena FROM Cat_Indigena";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<IndigenaItem> listaIndigena= new List<IndigenaItem>();

                            // Agregar elemento por defecto
                            listaIndigena.Add(new IndigenaItem{ Clave = "-- Seleccione --" });

                            // Recorrer y agregar a la lista
                            while (reader.Read())
                            {
                                listaIndigena.Add(new IndigenaItem
                                {
                                    Clave = reader["Id_Indigena"].ToString()
                                });
                            }

                            // Asignar al ComboBox
                            comboIndigena.DataSource = null;
                            comboIndigena.DataSource = listaIndigena;
                            comboIndigena.DisplayMember = "Clave";
                            // ⚠️ NO uses ValueMember porque no hay clave

                            if (comboIndigena.Items.Count > 0)
                            {
                                comboIndigena.SelectedIndex = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar indigena: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void obtenerDiscapacidad()
        {
            using (SqlConnection conn = new SqlConnection(LoginForm.CadenaDeConexionGlobal))
            {
                String query = "SELECT Id_Discapacidad FROM Cat_Discapacidad";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<DiscapacidadItem> listaDiscapacidad = new List<DiscapacidadItem>();

                            // Agregar elemento por defecto
                            listaDiscapacidad.Add(new DiscapacidadItem { Clave = "-- Seleccione --" });

                            // Recorrer y agregar a la lista
                            while (reader.Read())
                            {
                                listaDiscapacidad.Add(new DiscapacidadItem
                                {
                                    Clave = reader["Id_Discapacidad"].ToString()
                                });
                            }

                            // Asignar al ComboBox
                            comboDiscapacidad.DataSource = null;
                            comboDiscapacidad.DataSource = listaDiscapacidad;
                            comboDiscapacidad.DisplayMember = "Clave";
                            // ⚠️ NO uses ValueMember porque no hay clave

                            if (comboDiscapacidad.Items.Count > 0)
                            {
                                comboDiscapacidad.SelectedIndex = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar discapacidad: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void obtenerTipoDiscapacidad()
        {
            using (SqlConnection conn = new SqlConnection(LoginForm.CadenaDeConexionGlobal))
            {
                string query = "SELECT Tipo_Discapacidad FROM Cat_Tipo_Discapacidad WHERE Id_Discapacidad = 'SI'";
                // Si también tienes columna de clave/ID, cámbialo a:
                // string query = "SELECT Id_Tipo_Discapacidad, Tipo_Discapacidad FROM Cat_Tipo_Discapacidad WHERE Id_Discapacidad = 'SI'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<TipoDiscapacidadItem> listaTipoDiscapacidad = new List<TipoDiscapacidadItem>();

                            // Elemento por defecto en Descripcion
                            listaTipoDiscapacidad.Add(new TipoDiscapacidadItem
                            {
                                Clave = string.Empty,
                                Descripcion = "-- Seleccione --"
                            });

                            while (reader.Read())
                            {
                                listaTipoDiscapacidad.Add(new TipoDiscapacidadItem
                                {
                                    // Si no hay columna de clave en el SELECT, déjalo vacío o asigna la que corresponda
                                    Clave = string.Empty,
                                    Descripcion = reader["Tipo_Discapacidad"] == DBNull.Value
                                        ? string.Empty
                                        : reader["Tipo_Discapacidad"].ToString()
                                });
                            }

                            comboTipoDiscapacidad.DataSource = null;
                            comboTipoDiscapacidad.DataSource = listaTipoDiscapacidad;
                            comboTipoDiscapacidad.DisplayMember = "Descripcion";
                            // Sin ValueMember porque aquí trabajas con el objeto TipoDiscapacidadItem

                            if (comboTipoDiscapacidad.Items.Count > 0)
                            {
                                comboTipoDiscapacidad.SelectedIndex = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar tipo discapacidad: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void obtenerAfrodescendiente()
        {
            using (SqlConnection conn = new SqlConnection(LoginForm.CadenaDeConexionGlobal))
            {
                String query = "SELECT Id_Afrodescendiente FROM Cat_Afrodescendiente";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<AfrodescendienteItem> listaAfrodescendiente = new List<AfrodescendienteItem>();

                            // Agregar elemento por defecto
                            listaAfrodescendiente.Add(new AfrodescendienteItem { Clave = "-- Seleccione --" });

                            // Recorrer y agregar a la lista
                            while (reader.Read())
                            {
                                listaAfrodescendiente.Add(new AfrodescendienteItem
                                {
                                    Clave = reader["Id_Afrodescendiente"].ToString()
                                });
                            }

                            // Asignar al ComboBox
                            comboAfrodescendiente.DataSource = null;
                            comboAfrodescendiente.DataSource = listaAfrodescendiente;
                            comboAfrodescendiente.DisplayMember = "Clave";
                            // ⚠️ NO uses ValueMember porque no hay clave

                            if (comboAfrodescendiente.Items.Count > 0)
                            {
                                comboAfrodescendiente.SelectedIndex = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar Afrodescendiente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void obtenerMigrante()
        {
            using (SqlConnection conn = new SqlConnection(LoginForm.CadenaDeConexionGlobal))
            {
                String query = "SELECT Id_Migrante FROM Cat_Migrante";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<MigranteItem> listaMigrante = new List<MigranteItem>();

                            // Agregar elemento por defecto
                            listaMigrante.Add(new MigranteItem { Clave = "-- Seleccione --" });

                            // Recorrer y agregar a la lista
                            while (reader.Read())
                            {
                                listaMigrante.Add(new MigranteItem
                                {
                                    Clave = reader["Id_Migrante"].ToString()
                                });
                            }

                            // Asignar al ComboBox
                            comboMigrante.DataSource = null;
                            comboMigrante.DataSource = listaMigrante;
                            comboMigrante.DisplayMember = "Clave";
                            // ⚠️ NO uses ValueMember porque no hay clave

                            if (comboMigrante.Items.Count > 0)
                            {
                                comboMigrante.SelectedIndex = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar Migrante: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void comboDiscapacidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            string valorSeleccionado = ObtenerValorComboDiscapacidad();

            if (string.Equals(valorSeleccionado?.Trim(), "SI", StringComparison.OrdinalIgnoreCase))
            {
                comboTipoDiscapacidad.Enabled = true;
                obtenerTipoDiscapacidad();
            }
            else
            {
                comboTipoDiscapacidad.DataSource = null;
                comboTipoDiscapacidad.Items.Clear();
                comboTipoDiscapacidad.Enabled = false;
            }
        }

        private string ObtenerValorComboDiscapacidad()
        {
            if (comboDiscapacidad.SelectedItem is DiscapacidadItem item)
            {
                return item.Clave ?? string.Empty;
            }

            return string.Empty;
        }
    } //Fin clase
} //Fin namespace

