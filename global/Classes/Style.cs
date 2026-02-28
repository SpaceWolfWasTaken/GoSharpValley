using System.Collections.Generic;

public partial class Style(string name, string icon) : Upgradable(
	name,
	new Dictionary<Enums.ItemEnum, int>
			{
				{Enums.ItemEnum.WOOD, 8},
				{Enums.ItemEnum.WHEAT, 6}
			},
	icon
	)
{
}
