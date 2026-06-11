// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("uDs1Ogq4OzA4uDs7OsDgf4BpFto2cjSxMIZHtq2WOQV7BEZhjNm5WdzrqXagwbTrCSXwlJRhJEL/mFD0sBbwnpzXceI/9ewIQG3D/bM4+abtyDvrZKLFpzPLPiNVs0sysu0EiVT1fK0+/jEQkF5mPUMejm9Hc7V2Crg7GAo3PDMQvHK8zTc7Ozs/OjlmgFoNXMgJebFdh6nl2RuQHlybytyupnQbww70aiSNzB/PYxsiFx3Gll2D8NCBXlxeMZAJZU3lz37g7/ygc52Nvgbdy6YHddJTPd3/Bo++PVwjDKgoeil2urAcjPlVgs4QBlBoJh5Pr9rAJ3tHR3B0DNjG5RWoPI/XeZCCQlwTzkryASYjWZcn9LsqrNUZK72qczh4Bzg5Ozo7");
        private static int[] order = new int[] { 1,12,7,3,6,7,12,11,9,10,12,11,13,13,14 };
        private static int key = 58;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
