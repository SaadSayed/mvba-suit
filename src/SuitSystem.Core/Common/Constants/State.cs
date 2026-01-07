using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	[System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "IdentifierTypo")]
	public class State : NamedConstant<State>
	{
		public static readonly State Unknown = new State("xu", "XU", "Unknown", 1, "", Country.Unknown, false, false);
		public static readonly State Foreign = new State("xf", "XF", "Foreign", 2, "foreign", Country.Other, false, false);

		public static readonly State Alabama = new State("al", "AL", "Alabama", 10, "Alabama", Country.UnitedStates);
		public static readonly State Alaska = new State("ak", "AK", "Alaska", 11, "Alaska", Country.UnitedStates);
		public static readonly State AmericanSamoa = new State("as", "AS", "American Samoa", 61, "American Samoa", Country.UnitedStates);
		public static readonly State Arizona = new State("az", "AZ", "Arizona", 12, "Arizona", Country.UnitedStates);
		public static readonly State Arkansas = new State("ar", "AR", "Arkansas", 13, "Arkansas", Country.UnitedStates);
		public static readonly State ArmedForcesAmericas = new State("aa", "AA", "Armed Forces - Americas", 69, "AA", Country.UnitedStates);
		public static readonly State ArmedForcesEurope = new State("ae", "AE", "Armed Forces - Europe, Canada, Middle East, Africa", 70, "AE", Country.UnitedStates);
		public static readonly State ArmedForcesPacific = new State("ap", "AP", "Armed Forces - Pacific", 71, "AP", Country.UnitedStates);
		public static readonly State California = new State("ca", "CA", "California", 14, "California", Country.UnitedStates);
		public static readonly State Colorado = new State("co", "CO", "Colorado", 15, "Colorado", Country.UnitedStates);
		public static readonly State Connecticut = new State("ct", "CT", "Connecticut", 16, "Connecticut", Country.UnitedStates);
		public static readonly State Delaware = new State("de", "DE", "Delaware", 18, "Delaware", Country.UnitedStates);
		public static readonly State DistrictOfColumbia = new State("dc", "DC", "District of Columbia", 17, "Dist of Columbia", Country.UnitedStates);
		public static readonly State FederalStatesOfMicronesia = new State("fm", "FM", "Federal States of Micronesia", 66, "Federal States of Micronesia", Country.UnitedStates);
		public static readonly State Florida = new State("fl", "FL", "Florida", 19, "Florida", Country.UnitedStates);
		public static readonly State Georgia = new State("ga", "GA", "Georgia", 20, "Georgia", Country.UnitedStates);
		public static readonly State Guam = new State("gu", "GU", "Guam", 62, "Guam", Country.UnitedStates);
		public static readonly State Hawaii = new State("hi", "HI", "Hawaii", 21, "Hawaii", Country.UnitedStates);
		public static readonly State Idaho = new State("id", "ID", "Idaho", 22, "Idaho", Country.UnitedStates);
		public static readonly State Illinois = new State("il", "IL", "Illinois", 23, "Illinois", Country.UnitedStates);
		public static readonly State Indiana = new State("in", "IN", "Indiana", 24, "Indiana", Country.UnitedStates);
		public static readonly State Iowa = new State("ia", "IA", "Iowa", 25, "Iowa", Country.UnitedStates);
		public static readonly State Kansas = new State("ks", "KS", "Kansas", 26, "Kansas", Country.UnitedStates);
		public static readonly State Kentucky = new State("ky", "KY", "Kentucky", 27, "Kentucky", Country.UnitedStates);
		public static readonly State Louisiana = new State("la", "LA", "Louisiana", 28, "Louisiana", Country.UnitedStates, true, true, "Parish");
		public static readonly State Maine = new State("me", "ME", "Maine", 29, "Maine", Country.UnitedStates);
		public static readonly State MarshallIslands = new State("mh", "MH", "Marshall Islands", 67, "Marshall Islands", Country.UnitedStates);
		public static readonly State Maryland = new State("md", "MD", "Maryland", 30, "Maryland", Country.UnitedStates);
		public static readonly State Massachusetts = new State("ma", "MA", "Massachusetts", 31, "Massachusetts", Country.UnitedStates);
		public static readonly State Michigan = new State("mi", "MI", "Michigan", 32, "Michigan", Country.UnitedStates);
		public static readonly State Minnesota = new State("mn", "MN", "Minnesota", 33, "Minnesota", Country.UnitedStates);
		public static readonly State Mississippi = new State("ms", "MS", "Mississippi", 34, "Mississippi", Country.UnitedStates);
		public static readonly State Missouri = new State("mo", "MO", "Missouri", 35, "Missouri", Country.UnitedStates);
		public static readonly State Montana = new State("mt", "MT", "Montana", 36, "Montana", Country.UnitedStates);
		public static readonly State Nebraska = new State("ne", "NE", "Nebraska", 37, "Nebraska", Country.UnitedStates);
		public static readonly State Nevada = new State("nv", "NV", "Nevada", 38, "Nevada", Country.UnitedStates);
		public static readonly State NewHampshire = new State("nh", "NH", "New Hampshire", 39, "New Hampshire", Country.UnitedStates);
		public static readonly State NewJersey = new State("nj", "NJ", "New Jersey", 40, "New Jersey", Country.UnitedStates);
		public static readonly State NewMexico = new State("nm", "NM", "New Mexico", 41, "New Mexico", Country.UnitedStates);
		public static readonly State NewYork = new State("ny", "NY", "New York", 42, "New York", Country.UnitedStates);
		public static readonly State NorthCarolina = new State("nc", "NC", "North Carolina", 43, "North Carolina", Country.UnitedStates);
		public static readonly State NorthDakota = new State("nd", "ND", "North Dakota", 44, "North Dakota", Country.UnitedStates);
		public static readonly State NorthernMarianaIslands = new State("mp", "MP", "Northern Mariana Islands", 63, "Northern Mariana Islands", Country.UnitedStates);
		public static readonly State Ohio = new State("oh", "OH", "Ohio", 45, "Ohio", Country.UnitedStates);
		public static readonly State Oklahoma = new State("ok", "OK", "Oklahoma", 46, "Oklahoma", Country.UnitedStates);
		public static readonly State Oregon = new State("or", "OR", "Oregon", 47, "Oregon", Country.UnitedStates);
		public static readonly State Palau = new State("pw", "PW", "Palau", 68, "Palau", Country.UnitedStates);
		public static readonly State Pennsylvania = new State("pa", "PA", "Pennsylvania", 48, "Pennsylvania", Country.UnitedStates);
		public static readonly State PuertoRico = new State("pr", "PR", "Puerto Rico", 64, "Puerto Rico", Country.UnitedStates);
		public static readonly State RhodeIsland = new State("ri", "RI", "Rhode Island", 49, "Rhode Island", Country.UnitedStates);
		public static readonly State SouthCarolina = new State("sc", "SC", "South Carolina", 50, "South Carolina", Country.UnitedStates);
		public static readonly State SouthDakota = new State("sd", "SD", "South Dakota", 51, "South Dakota", Country.UnitedStates);
		public static readonly State Tennessee = new State("tn", "TN", "Tennessee", 52, "Tennessee", Country.UnitedStates);
		[DefaultKey]
		public static readonly State Texas = new State("tx", "TX", "Texas", 53, "Texas", Country.UnitedStates);
		public static readonly State Utah = new State("ut", "UT", "Utah", 54, "Utah", Country.UnitedStates);
		public static readonly State Vermont = new State("vt", "VT", "Vermont", 55, "Vermont", Country.UnitedStates);
		public static readonly State VirginIslands = new State("vi", "VI", "Virgin Islands", 65, "Virgin Islands", Country.UnitedStates);
		public static readonly State Virginia = new State("va", "VA", "Virginia", 56, "Virginia", Country.UnitedStates);
		public static readonly State Washington = new State("wa", "WA", "Washington", 57, "Washington", Country.UnitedStates);
		public static readonly State WestVirginia = new State("wv", "WV", "West Virginia", 58, "West Virginia", Country.UnitedStates);
		public static readonly State Wisconsin = new State("wi", "WI", "Wisconsin", 59, "Wisconsin", Country.UnitedStates);
		public static readonly State Wyoming = new State("wy", "WY", "Wyoming", 60, "Wyoming", Country.UnitedStates);

		public static readonly State Alberta = new State("ca-ab", "AB", "Alberta", 100, "Alberta", Country.Canada);
		public static readonly State BritishColumbia = new State("ca-bc", "BC", "British Columbia", 101, "British Columbia", Country.Canada);
		public static readonly State Manitoba = new State("ca-mb", "MB", "Manitoba", 102, "Manitoba", Country.Canada);
		public static readonly State NewBrunswick = new State("ca-nb", "NB", "New Brunswick", 103, "New Brunswick", Country.Canada);
		public static readonly State NewfoundlandAndLabrador = new State("ca-nl", "NL", "Newfoundland or Labrador", 104, "Newfoundland and Labrador", Country.Canada);
		public static readonly State NorthwestTerritories = new State("ca-nt", "NT", "Northwest Territories", 105, "Northwest Territories", Country.Canada, true, false);
		public static readonly State NovaScotia = new State("ca-ns", "NS", "Nova Scotia", 106, "Nova Scotia", Country.Canada);
		public static readonly State Nunavut = new State("ca-nu", "NU", "Nunavut", 107, "Nunavut", Country.Canada, true, false);
		public static readonly State Ontario = new State("ca-on", "ON", "Ontario", 108, "Ontario", Country.Canada);
		public static readonly State PrinceEdwardIsland = new State("ca-pe", "PE", "Prince Edward Island", 109, "Prince Edward Island", Country.Canada);
		public static readonly State Saskatchewan = new State("ca-sk", "SK", "Saskatchewan", 110, "Saskatchewan", Country.Canada);
		public static readonly State Quebec = new State("ca-qc", "QC", "Quebec", 111, "Quebec", Country.Canada);
		public static readonly State Yukon = new State("ca-yt", "YT", "Yukon", 112, "Yukon", Country.Canada, true, false);

		public static readonly State Aguascalientes = new State("mx-ags", "AG", "Aguascalientes", 120, "Aguascalientes", Country.Mexico);
		public static readonly State BajaCalifornia = new State("mx-bc", "BC", "Baja California", 121, "Baja California", Country.Mexico);
		public static readonly State BajaCaliforniaNorte = new State("mx-bcn", "BN", "Baja California Norte", 122, "Baja California Norte", Country.Mexico);
		public static readonly State BajaCaliforniaSur = new State("mx-bcs", "BS", "Baja California Sur", 122, "Baja California Sur", Country.Mexico);
		public static readonly State Campeche = new State("mx-cam", "CM", "Campeche", 123, "Campeche", Country.Mexico);
		public static readonly State Chiapas = new State("mx-chis", "CS", "Chiapas", 124, "Chiapas", Country.Mexico);
		public static readonly State Chihuahua = new State("mx-chih", "CH", "Chihuahua", 125, "Chihuahua", Country.Mexico);
		public static readonly State Coahuila = new State("mx-coah", "CO", "Coahuila", 126, "Coahuila", Country.Mexico);
		public static readonly State Colima = new State("mx-col", "CL", "Colima", 127, "Colima", Country.Mexico);
		public static readonly State DistritoFederal = new State("mx-df", "DF", "Distrito Federal", 128, "Distrito Federal", Country.Mexico);
		public static readonly State Durango = new State("mx-dgo", "DG", "Durango", 129, "Durango", Country.Mexico);
		public static readonly State Guanajuato = new State("mx-gto", "GT", "Guanajuato", 130, "Guanajuato", Country.Mexico);
		public static readonly State Guerrero = new State("mx-gro", "GR", "Guerrero", 131, "Guerrero", Country.Mexico);
		public static readonly State Hidalgo = new State("mx-hgo", "HG", "Hidalgo", 132, "Hidalgo", Country.Mexico);
		public static readonly State Jalisco = new State("mx-jal", "JA", "Jalisco", 133, "Jalisco", Country.Mexico);
		public static readonly State Mexico = new State("mx-mex", "MX", "Mexico", 134, "Mexico", Country.Mexico);
		public static readonly State Michoacan = new State("mx-mich", "MI", "Michoacan", 135, "Michoacan", Country.Mexico);
		public static readonly State Morelos = new State("mx-mor", "MO", "Morelos", 136, "Morelos", Country.Mexico);
		public static readonly State Nayarit = new State("mx-nay", "NA", "Nayarit", 137, "Nayarit", Country.Mexico);
		public static readonly State NuevoLeon = new State("mx-nl", "NL", "Nuevo Leon", 138, "Nuevo Leon", Country.Mexico);
		public static readonly State Oaxaca = new State("mx-oax", "OA", "Oaxaca", 139, "Oaxaca", Country.Mexico);
		public static readonly State Puebla = new State("mx-pue", "PU", "Puebla", 140, "Puebla", Country.Mexico);
		public static readonly State Queretaro = new State("mx-qro", "QT", "Queretaro", 141, "Queretaro", Country.Mexico);
		public static readonly State QuintanaRoo = new State("mx-qroo", "QR", "Quintana Roo", 142, "Quintana Roo", Country.Mexico);
		public static readonly State SanLuisPotosi = new State("mx-slp", "SL", "San Luis Potosi", 143, "San Luis Potosi", Country.Mexico);
		public static readonly State Sinaloa = new State("mx-sin", "SI", "Sinaloa", 144, "Sinaloa", Country.Mexico);
		public static readonly State Sonora = new State("mx-son", "SO", "Sonora", 145, "Sonora", Country.Mexico);
		public static readonly State Tabasco = new State("mx-tab", "TB", "Tabasco", 146, "Tabasco", Country.Mexico);
		public static readonly State Tamaulipas = new State("mx-tamps", "TM", "Tamaulipas", 147, "Tamaulipas", Country.Mexico);
		public static readonly State Tlaxcala = new State("mx-tlax", "TL", "Tlaxcala", 148, "Tlaxcala", Country.Mexico);
		public static readonly State Veracruz = new State("mx-ver", "VE", "Veracruz", 149, "Veracruz", Country.Mexico);
		public static readonly State Yucatan = new State("mx-yuc", "YU", "Yucatan", 150, "Yucatan", Country.Mexico);
		public static readonly State Zacatecas = new State("mx-zac", "ZA", "Zacatecas", 151, "Zacatecas", Country.Mexico);

		public static readonly State AustralianCapitalTerritory = new State("as-act", "ACT", "Australian Capital Territory", 160, "Australian Capital Territory", Country.Australia, true, false);
		public static readonly State NewSouthWales = new State("as-nsw", "NSW", "New South Wales", 161, "New South Wales", Country.Australia, true, false);
		public static readonly State NorthernTerritory = new State("as-nt", "NSW", "Northern Territory", 162, "Northern Territory", Country.Australia, true, false);
		public static readonly State Queensland = new State("as-qld", "QLD", "Queensland", 163, "Queensland", Country.Australia, true, false);
		public static readonly State SouthAustralia = new State("as-sa", "SA", "South Australia", 164, "South Australia", Country.Australia, true, false);
		public static readonly State Tasmania = new State("as-tas", "TAS", "Tasmania", 165, "Tasmania", Country.Australia, true, false);
		public static readonly State Victoria = new State("as-vic", "VIC", "Victoria", 166, "Victoria", Country.Australia, true, false);
		public static readonly State WesternAustralia = new State("as-wa", "WA", "Western Australia", 167, "Western Australia", Country.Australia, true, false);

        [CanBeNull]
		private static Dictionary<string, State> _statesByName;


		private State(string key, string stateCode, string description, int displayOrder, string templateText, Country country, bool isState = true, bool isSupportedByEFileTexas = true, string countyDescriptor = "County")
		{
			StateCode = stateCode;
			Description = description;
			DisplayOrder = displayOrder;
			IsState = isState;
			TemplateText = templateText;
			Country = country;
			IsSupportedByEFileTexas = isSupportedByEFileTexas;
			CountyDescriptor = countyDescriptor;
			if (!description.Equals(key, StringComparison.InvariantCultureIgnoreCase))
			{
				Add(description, this);
			}
			Add(key, this);
		}

		public Country Country { get; }
		public string CountyDescriptor { get; }
		public string Description { get; }
		public int DisplayOrder { get; }
		public bool IsState { get; }
		public string StateCode { get; }
		public bool IsSupportedByEFileTexas { get; }
		public string TemplateText { get; }

        [NotNull]
		public static string GetNonNullDescription([CanBeNull] State state)
		{
			return state is null ? "" : state.Description;
		}

        [NotNull]
        public static string GetNonNullKey([CanBeNull] State state)
		{
			return state is null ? "" : state.Key;
		}

		public static string GetNonNullStateCode([CanBeNull] State state)
		{
			return state is null ? "" : state.StateCode;
		}

        [CanBeNull]
		public static State GetStateByName([CanBeNull] string stateName)
		{
			if (stateName is null)
			{
				return null;
			}
			if (_statesByName is null)
			{
				_statesByName = GetAll()
					.GroupBy(x => x.Description.ToLower())
					.Where(x => x.Count() == 1)
					.ToDictionary(x => x.Key, x => x.First());
			}

			_statesByName.TryGetValue(stateName.ToLower(), out var state);
			return state;
		}
	}
}