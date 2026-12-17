using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Graph_DB
{
    public partial class Form1 : Form
    {
        const int VertexSize = 50;
        Vertex selected = null;
        Vertex Selected
        {
            get => selected;
            set
            {
                selected = value;
                if(selected!=null)
                {
                    textBoxName.Visible = true;
                    buttonDelete.Visible = true;
                }
                else
                {
                    textBoxName.Visible = false;
                    buttonDelete.Visible = false;
                }
            }
        }
        DBDataContext db = new DBDataContext();
        public Form1()
        {
            DoubleBuffered = true;
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            foreach(Vertex v in db.Vertexes)
            {
                e.Graphics.FillEllipse(Brushes.Blue, v.X, v.Y, VertexSize, VertexSize);
                if(v==Selected)
                {
                    e.Graphics.DrawEllipse(Pens.Red, v.X, v.Y, VertexSize, VertexSize);
                }

                e.Graphics.DrawString(v.Name, new Font("Arial", VertexSize/3), Brushes.Black, v.X + VertexSize, v.Y);
            }

            foreach (Edge edge in db.Edges)
            {
                e.Graphics.DrawLine(Pens.Black,
                    edge.Vertex.X + VertexSize/2,
                    edge.Vertex.Y + VertexSize/2,
                    edge.Vertex1.X + VertexSize/2,
                    edge.Vertex1.Y + VertexSize/2);
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            start = e.Location;
            if(e.Button == MouseButtons.Left)
            {
                Vertex selectedTmp = db.Vertexes.AsEnumerable().
                                  FirstOrDefault(v => distance(e.Location, new Point(v.X+VertexSize/2, v.Y+VertexSize/2)) < VertexSize );
                if(Selected != null &&
                   selectedTmp != null &&
                   Selected != selectedTmp)
                {
                    Edge nEdge = new Edge();
                    nEdge.Vertex = Selected;
                    nEdge.Vertex1 = selectedTmp;
                    Selected = null;
                    db.SubmitChanges();
                    Invalidate();
                }
                else if (selectedTmp != null)
                {
                    Selected = selectedTmp;
                    textBoxName.Text = selected.Name;
                }
                else
                {
                    Vertex nVertex = new Vertex();
                    nVertex.X = e.X - VertexSize/2;
                    nVertex.Y = e.Y - VertexSize / 2;
                    nVertex.Name = "";
                    db.Vertexes.InsertOnSubmit(nVertex);
                    db.SubmitChanges();
                    Selected = nVertex;
                    textBoxName.Text = nVertex.Name;
                    textBoxName.Focus();
                    Invalidate();
                    
                }
                Invalidate();
            }
        }

        private double distance(Point p1, Point p2)
        {
            return Math.Sqrt(Math.Pow(p1.X-p2.X,2) + Math.Pow(p1.Y-p2.Y,2));
        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
            if(Selected != null)
            {
                Selected.Name = textBoxName.Text;
                db.SubmitChanges();
                Invalidate();
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if(Selected != null)
            {
                db.Edges.DeleteAllOnSubmit(Selected.Edges);
                db.Edges.DeleteAllOnSubmit(Selected.Edges1);

                db.Vertexes.DeleteOnSubmit(Selected);
                Selected = null;

                db.SubmitChanges();
                Invalidate();
            }
        }

        Point start;
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (Selected != null)
                {
                    Selected.X += e.X - start.X;
                    Selected.Y += e.Y - start.Y;
                    Invalidate();
                    start = e.Location;
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                Selected = null;
                Invalidate();
            }
        }
    }
}
