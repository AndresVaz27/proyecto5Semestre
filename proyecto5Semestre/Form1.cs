using AxAXVLC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InTheHand.Net.Bluetooth;

namespace proyecto5Semestre
{
    public partial class Form1 : Form
    {
        private List<string> listaRutas = new List<string>(); // para guardar las rutas completas
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Buscar dispositivos USB al cargar el formulario
            CheckUSBDevices();
        }
        private void CheckUSBDevices()
        {
            try
            {
                DriveInfo[] allDrives = DriveInfo.GetDrives();

                foreach (DriveInfo drive in allDrives)
                {
                    if (drive.DriveType == DriveType.Removable && drive.IsReady)
                    {
                        string usbPath = drive.RootDirectory.FullName;
                        string musicFolder = Directory.GetDirectories(usbPath, "Musica", SearchOption.AllDirectories)
                                                      .FirstOrDefault();

                        if (musicFolder != null)
                        {
                            MessageBox.Show($"Carpeta 'Musica' detectada en: {musicFolder}");

                            string[] extensiones = { ".mp3", ".wav", ".mp4", ".mkv", ".avi" };

                            var archivos = Directory.GetFiles(musicFolder, "*.*", SearchOption.AllDirectories)
                                .Where(f => extensiones.Contains(Path.GetExtension(f).ToLower()))
                                .ToArray();

                            if (archivos.Length == 0)
                            {
                                MessageBox.Show("No se encontraron archivos de música o video en la carpeta 'Musica'.");
                                return;
                            }

                            listBox1.Items.Clear();
                            listaRutas.Clear();
                            vlcControl.playlist.items.clear();

                            foreach (var file in archivos)
                            {
                                listBox1.Items.Add(Path.GetFileName(file));
                                listaRutas.Add(file);

                                string uri = "file:///" + file.Replace("\\", "/");
                                vlcControl.playlist.add(uri, Path.GetFileName(file), null);
                            }

                            MessageBox.Show($"Se cargaron {archivos.Length} archivos desde la USB.");
                            listBox1.SelectedIndex++;
                        }
                        else
                        {
                            MessageBox.Show($"No se encontró la carpeta 'Musica' en {drive.Name}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar la carpeta de música: " + ex.Message);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            vlcControl.playlist.prev();
            
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            vlcControl.playlist.next();
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una canción para eliminar.");
                return;
            }

            int index = listBox1.SelectedIndex;

            try
            {
                // 1️⃣ Eliminar de la lista visual
                listBox1.Items.RemoveAt(index);

                // 2️⃣ Eliminar de la lista de rutas
                listaRutas.RemoveAt(index);

                // 3️⃣ Limpiar y volver a crear la playlist del VLC
                vlcControl.playlist.items.clear();

                for (int i = 0; i < listaRutas.Count; i++)
                {
                    string uri = "file:///" + listaRutas[i].Replace("\\", "/");
                    vlcControl.playlist.add(uri, Path.GetFileName(listaRutas[i]), null);
                }
                if (listBox1.Items.Count > 0)
                {
                    int newIndex = Math.Min(index, listBox1.Items.Count - 1);
                    listBox1.SelectedIndex = newIndex;
                }
                MessageBox.Show("Canción eliminada de la lista de reproducción.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la canción: " + ex.Message);
            }
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            if (listaRutas.Count == 0)
            {
                MessageBox.Show("No hay canciones cargadas en la lista de reproducción.");
                return;
            }

            try
            {
                // 1️⃣ Mezclar la lista de rutas
                listaRutas = listaRutas.OrderBy(x => random.Next()).ToList();

                // 2️⃣ Actualizar el ListBox con el nuevo orden
                listBox1.Items.Clear();
                foreach (var ruta in listaRutas)
                {
                    listBox1.Items.Add(Path.GetFileName(ruta));
                }

                // 3️⃣ Reconstruir la playlist de VLC con el nuevo orden
                vlcControl.playlist.items.clear();

                foreach (var ruta in listaRutas)
                {
                    string uri = "file:///" + ruta.Replace("\\", "/");
                    vlcControl.playlist.add(uri, Path.GetFileName(ruta), null);
                }

                // 4️⃣ Reproducir la primera canción de la lista aleatoria
                vlcControl.playlist.playItem(0);
                listBox1.SelectedIndex = 0;

                MessageBox.Show("Lista de reproducción mezclada y actualizada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al reproducir en modo aleatorio: " + ex.Message);
            }
        }

        private void btnBluetooth_Click(object sender, EventArgs e)
        {
            try
            {
                // Abre el asistente de envío de archivos Bluetooth nativo de Windows
                System.Diagnostics.Process.Start("fsquirt.exe");
                MessageBox.Show("Se abrió el asistente de envío Bluetooth de Windows.\nSelecciona tu dispositivo y envía el archivo manualmente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar envío Bluetooth: " + ex.Message);
            }
        }
        
    }
}
