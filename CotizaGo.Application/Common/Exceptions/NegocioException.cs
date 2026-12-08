namespace CotizaGo.Application.Common.Exceptions;
public class NegocioException(string mensaje) : Exception(mensaje) { }
public class NoEncontradoException(string mensaje) : Exception(mensaje) { }
public class CredencialesException() : Exception("Credenciales incorrectas.") { }
public class ConflictoException(string mensaje) : Exception(mensaje) { }
