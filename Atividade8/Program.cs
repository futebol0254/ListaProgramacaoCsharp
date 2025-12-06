int[] vetorA = { 5, 7, 2, 3, 4 };

int[] vetorB = { 2, 9, 5, 7, 1 };

int[] vetorC = vetorA.Concat(vetorB).ToArray();



for (int i = 0; i < vetorC.Length; i++)  
{
    
    for (int j = 0; j < vetorC.Length - 1; j++) 
    {
        
        if (vetorC[j] > vetorC[j + 1])
        {
            
            int temp = vetorC[j];
            vetorC[j] = vetorC[j + 1];
            vetorC[j + 1] = temp;
        }

    }


}

for (int i = 0; i < vetorC.Length; i++)
{
    Console.Write(vetorC[i] + " ");

}