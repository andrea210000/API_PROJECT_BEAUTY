namespace API_PROJECT_BEAUTY.DTOs;
public class ResumenItemResenaDto{public int Id{get;set;}public double Promedio{get;set;}public int Total{get;set;}}
public class ResumenResenasDto{public double PromedioGeneral{get;set;}public int Total{get;set;}public List<ResumenItemResenaDto> Servicios{get;set;}=new();public List<ResumenItemResenaDto> Productos{get;set;}=new();}
