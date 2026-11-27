using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Task9.Models;

namespace Task9
{
    public partial class Form1 : Form
    {
        private readonly DataGridView grid;
        private readonly Label lblStatus;
        private readonly ClinicContext ctx = new();

        public Form1()
        {
            Text = "Клиника — Лаба 3 (EF Core)";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;

            var top = new Panel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(10) };

            var btnPositions = new Button { Text = "Позиции (одна таблица)", Width = 190, Location = new Point(10, 12) };
            var btnUsers = new Button { Text = "Пользователи + позиция (Include)", Width = 220, Location = new Point(210, 12) };
            var btnVisits = new Button { Text = "Визиты + пациент/доктор/тип (Include x3)", Width = 300, Location = new Point(440, 12) };

            btnPositions.Click += (_, _) => LoadPositions();
            btnUsers.Click += (_, _) => LoadUsersWithPosition();
            btnVisits.Click += (_, _) => LoadVisitsWithAll();

            top.Controls.AddRange(new Control[] { btnPositions, btnUsers, btnVisits });

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Font = new Font("Segoe UI", 9F)
            };

            Controls.Add(grid);
            Controls.Add(lblStatus);
            Controls.Add(top);
        }

        private void LoadPositions()
        {
            var data = ctx.Positions
                .Select(p => new { p.Id, p.Name })
                .ToList();

            grid.DataSource = data;
            lblStatus.Text = $"Записей: {data.Count}";
        }

        private void LoadUsersWithPosition()
        {
            var data = ctx.Users
                .Include(u => u.Position)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Login,
                    Position = u.Position.Name
                })
                .ToList();

            grid.DataSource = data;
            lblStatus.Text = $"Записей: {data.Count}";
        }

        private void LoadVisitsWithAll()
        {
            var data = ctx.Visits
                .Include(v => v.Patient)
                .Include(v => v.Doctor)
                .Include(v => v.VisitType)
                .Select(v => new
                {
                    v.Id,
                    Pacient = v.Patient.FullName,
                    Doctor = v.Doctor.FullName,
                    Type = v.VisitType.Name,
                    v.RecordDate,
                    v.VisitDate,
                    v.VisitTime
                })
                .ToList();

            grid.DataSource = data;
            lblStatus.Text = $"Записей: {data.Count}";
        }
    }
}
