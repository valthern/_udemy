local cadena = "Hola Mundo"

local bytesString = string.pack("c20", cadena) .. " Es el fin de la cadena."

print(bytesString)
print(#bytesString)
