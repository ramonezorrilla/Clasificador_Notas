using Microsoft.Data.SqlClient;

namespace Clasificador_Notas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClasificar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingresa el nombre del estudiante.",
                              "Campo requerido",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtNota.Text, out double nota))
            {
                MessageBox.Show("La nota debe ser un número válido.",
                              "Error de formato",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return;
            }

            if (nota < 0 || nota > 100)
            {
                MessageBox.Show("La nota debe estar entre 0 y 100.",
                              "Rango inválido",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            string letra;

            if (nota >= 90) letra = "A — Excelente";
            else if (nota >= 80) letra = "B — Muy Bueno";
            else if (nota >= 70) letra = "C — Bueno";
            else if (nota >= 60) letra = "D — Suficiente";
            else letra = "F — Reprobado";

            // ── Paso 5: estado con operador ternario ──
            string estado = nota >= 70 ? "APROBADO ✅" : "REPROBADO ❌";
            string beca = nota >= 90 ? "¡Candidato a beca! 🏆"
                                       : "No aplica (requiere ≥90)";

            // ── Paso 6: mostrar en el TextBox multilínea ──
            txtDetalle.Text =
                $"Estudiante : {nombre}\r\n" +
                $"Nota       : {nota}\r\n" +
                $"Letra      : {letra}\r\n" +
                $"Estado     : {estado}\r\n" +
                $"Beca       : {beca}";

        }
            public bool Insertar(string Estudiante, int Nota, string Letra, string Estado, string Beca)
        { 
            using (var con = ConexionDB.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                INSERT INTO Notas (Estudiante, Nota, Letra, Estado, Beca)
                VALUES (@Estudiante, @Nota, @Letra, @Estado, @Beca)", con))
            {
                // Parámetros con @ evitan SQL Injection
                cmd.Parameters.AddWithValue("@Estudiante", Estudiante);
                cmd.Parameters.AddWithValue("@Nota", Nota);
                cmd.Parameters.AddWithValue("@Letra", Letra);
                cmd.Parameters.AddWithValue("@Estado", Estado);
                cmd.Parameters.AddWithValue("@Beca", Beca);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;  // true = se insertó al menos 1 fila
               
            }

            Insertar( Estudiante,  Nota,  Letra,  Estado,  Beca);
        }
        

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

            txtNombre.Clear();
            txtNota.Clear();
            txtDetalle.Clear();
            txtNombre.Focus();

        }
    }
}
