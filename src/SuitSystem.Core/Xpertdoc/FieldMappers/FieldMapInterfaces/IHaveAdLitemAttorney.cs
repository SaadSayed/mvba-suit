using System;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveAdLitemAttorney
	{
		AttorneyModelForTemplates AdLitemAttorney { get; set; }
		string AdLitemAttorneyFee { get; set; }
		string CitationType { get; set; }
		bool HasAdLitemAttorney { get; set; }
		bool HasAdLitemAppointmentDate { get; set; }
		DateTime? AdLitemAppointmentDate { get; set; }
	}
}