using System;
public static class Enums
{
	public enum StyleEnum {BASIC, COWBOY, ENGLISH, BASEBALL, BEANIE, STRAW, CAP}
	public enum StateEnum {DEFAULT, FISHING, BUILDING, SHOP}
	public enum ToolEnum {AXE, HOE, SWORD, WATER, FISH, SEED}
	public enum MachineEnum {SPRINKLER, FISHER, SCARECROW, DELETE}
	public enum SeedEnum {TOMATO, CORN, PUMPKIN, WHEAT}
	public enum ItemEnum {WOOD, APPLE, TOMATO, CORN, WHEAT, PUMPKIN, FISH}
	public enum ShopEnum {MAIN, HAT}	
	
	public static int GetLength<T>() where T : Enum => Enum.GetNames(typeof(T)).Length;
}
