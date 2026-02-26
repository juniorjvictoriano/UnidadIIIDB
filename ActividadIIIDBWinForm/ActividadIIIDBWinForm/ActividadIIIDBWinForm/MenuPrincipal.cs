using System;
using System.Drawing;
using System.Windows.Forms;

namespace ActividadIIIDBWinForm
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            // Configurar el formulario como MDI Container
            this.IsMdiContainer = true;

            // Establecer color de fondo
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Configurar la barra de menú
            ConfigurarMenu();
        }

        private void ConfigurarMenu()
        {
            // Crear la barra de menú si no existe en el diseñador
            if (this.MainMenuStrip == null)
            {
                MenuStrip menuStrip = new MenuStrip();

                // Archivo Menu
                ToolStripMenuItem archivoMenu = new ToolStripMenuItem("Archivo");
                ToolStripMenuItem salirItem = new ToolStripMenuItem("Salir", null, Salir_Click);
                salirItem.ShortcutKeys = Keys.Alt | Keys.F4;
                archivoMenu.DropDownItems.Add(salirItem);

                // Mantenimientos Menu
                ToolStripMenuItem mantenimientosMenu = new ToolStripMenuItem("Mantenimientos");

                // Submenús de mantenimientos
                ToolStripMenuItem clientesItem = new ToolStripMenuItem("Clientes", null, Clientes_Click);
                //clientesItem.Image = Properties.Resources.clientes_icon; // Si tienes íconos

                ToolStripMenuItem categoriasItem = new ToolStripMenuItem("Categorías", null, Categorias_Click);
                ToolStripMenuItem proveedoresItem = new ToolStripMenuItem("Proveedores", null, Proveedores_Click);
                ToolStripMenuItem productosItem = new ToolStripMenuItem("Productos", null, Productos_Click);

                mantenimientosMenu.DropDownItems.AddRange(new ToolStripItem[] {
                    clientesItem,
                    categoriasItem,
                    proveedoresItem,
                    productosItem
                });

                // Ventana Menu
                ToolStripMenuItem ventanaMenu = new ToolStripMenuItem("Ventana");
                ToolStripMenuItem cerrarTodoItem = new ToolStripMenuItem("Cerrar Todo", null, CerrarTodo_Click);
                ToolStripMenuItem cascadaItem = new ToolStripMenuItem("Cascada", null, Cascada_Click);
                ToolStripMenuItem horizontalItem = new ToolStripMenuItem("Horizontal", null, Horizontal_Click);
                ToolStripMenuItem verticalItem = new ToolStripMenuItem("Vertical", null, Vertical_Click);

                ventanaMenu.DropDownItems.AddRange(new ToolStripItem[] {
                    cerrarTodoItem,
                    new ToolStripSeparator(),
                    cascadaItem,
                    horizontalItem,
                    verticalItem
                });

                // Ayuda Menu
                ToolStripMenuItem ayudaMenu = new ToolStripMenuItem("Ayuda");
                ToolStripMenuItem acercaItem = new ToolStripMenuItem("Acerca de...", null, AcercaDe_Click);
                ayudaMenu.DropDownItems.Add(acercaItem);

                // Agregar todos los menús al MenuStrip
                menuStrip.Items.AddRange(new ToolStripItem[] {
                    archivoMenu,
                    mantenimientosMenu,
                    ventanaMenu,
                    ayudaMenu
                });

                this.MainMenuStrip = menuStrip;
                this.Controls.Add(menuStrip);
            }
        }

        // Eventos para abrir formularios
        private void Clientes_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar si ya está abierto
                foreach (Form form in this.MdiChildren)
                {
                    if (form is FormClientes)
                    {
                        form.Activate();
                        return;
                    }
                }

                FormClientes form = new FormClientes();
                form.MdiParent = this;
                form.WindowState = FormWindowState.Maximized;
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir el formulario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Categorias_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form is FormCategorias)
                    {
                        form.Activate();
                        return;
                    }
                }

                FormCategorias frm = new FormCategorias();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir el formulario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Proveedores_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form is FormProveedores)
                    {
                        form.Activate();
                        return;
                    }
                }

                FormProveedores frm = new FormProveedores();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir el formulario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Productos_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form is FormProductos)
                    {
                        form.Activate();
                        return;
                    }
                }

                FormProductos frm = new FormProductos();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir el formulario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eventos del menú Archivo
        private void Salir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de salir de la aplicación?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Eventos del menú Ventana
        private void CerrarTodo_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }
        }

        private void Cascada_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void Horizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void Vertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        // Evento del menú Ayuda
        private void AcercaDe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistema de Gestión de Inventarios\nVersión 1.0\n\nDesarrollado para Actividad III DB WinForm",
                "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Evento para cerrar todos los formularios al cerrar el principal
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show("¿Está seguro de salir de la aplicación?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnFormClosing(e);
        }
    }
}