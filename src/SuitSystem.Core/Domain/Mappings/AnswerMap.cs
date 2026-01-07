using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class AnswerMap : DomainEntityMap<Answer>
	{
		public AnswerMap()
		{
			References(x => x.Case);
			Map(x => x.AnswerType)
				.CustomType(typeof(NamedConstantUserType<AnswerType>));
			Component(x => x.Attorney)
				.ColumnPrefix(nameof(Answer.Attorney));
			Map(x => x.AnswerDate);
			Map(x => x.AdLitemAppointmentDate);
			HasManyToMany(x => x.Defendants)
				.Cascade.SaveUpdate()
				.Table("DefendantAnswer");
		}
	}
}