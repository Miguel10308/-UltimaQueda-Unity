using System;

namespace UltimaQueda.Networking
{
    [Serializable]
    public class LoginRequest
    {
        public string username;
        public string password;
    }

    [Serializable]
    public class PlayerDto
    {
        public string username;
        public string role;
    }

    [Serializable]
    public class LoginResponse
    {
        public string token;
        public PlayerDto player;
        // gameData permanece no servidor como JSONB. A leitura integral será ligada
        // a um serializador compatível após validar o formato de todos os campos legados.
    }

    [Serializable]
    public class ApiError
    {
        public string error;
    }

    [Serializable]
    public class SaveEnvelope
    {
        public string gameData;
    }
}
