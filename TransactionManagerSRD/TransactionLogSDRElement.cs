using System;

namespace IDCP.TransactionManagerSRD
{
	public record class TransactionLogSDRElement
	{
#nullable enable
		public DateTime DTime { get { if (field.Kind == DateTimeKind.Utc) return field.ToLocalTime(); else return field; } set; }
		public string Time { get => DTime.ToLongTimeString(); }
		public int? AddedElementsCount { get; set; }
		public int? ModifiedElementsCount { get; set; }
		public int? DeletedElementsCount { get; set; }
		public string? AddedIds { get; set; }//details				
		public string? ModifiedIds { get; set; }//details		
		public string? DeletedIds { get; set; }//details
		public string? TransactionName { get; set; }
		public string? Categories { get; set; }
		public string? ActiveView { get; set; }
		public string? ModelName { get; set; }
		public string? ModelPath { get; set; }//details

		// ID SEARCH
		public OperationEnum SearchOperation = OperationEnum.NotFound;
		public enum OperationEnum
		{
			NotFound,
			Added,
			Modified,
			Deleted
		}
		public string SearchOperationInfo
		{
			get
			{
				if (SearchOperation == OperationEnum.Added) return "Создан";
				if (SearchOperation == OperationEnum.Modified) return "Изменен";
				if (SearchOperation == OperationEnum.Deleted) return "Удален";
				return "Не определено";
			}
		}
	}
}
