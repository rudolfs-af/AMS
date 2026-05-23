using AMS.Data;
using AMS.Models.Warehouse.SpareParts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Warehouse
{
	public partial class SparePartInlineView : UserControl
	{
		private readonly AMSDbContext _context;

		public SparePartInlineView(int sparePartId)
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			LoadData(sparePartId);
		}

		private void LoadData(int sparePartId)
		{
			var part = _context.SpareParts
				.Include(p => p.SparePartType)
				.Include(p => p.WarehouseLocation)
				.Include(p => p.History)
				.FirstOrDefault(p => p.Id == sparePartId);

			if (part == null)
			{
				DataContext = null;
				HistoryGrid.ItemsSource = null;
				return;
			}

			DataContext = part;

			HistoryGrid.ItemsSource = part.History
				.OrderByDescending(h => h.Date)
				.ToList();
		}

		private void HistoryGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
		{
			if (e.EditAction != DataGridEditAction.Commit)
				return;

			Dispatcher.BeginInvoke(new Action(() =>
			{
				_context.SaveChanges();
			}));
		}
	}
}