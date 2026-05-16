using System;
using System.IO.Compression;
using System.Runtime.Serialization;

namespace TurnBasedCombatGame
{
  class Program
  {
    static void Main(string[] args)
    {
      int playerHP=40;
      int enemyHP=20;

      int playerAttack=5;
      int enemyAttack=7;

      int healAmount=5;

      Random randomnum= new Random();

      while(playerHP>0 && enemyHP > 0)
      {
        //Player
       Console.WriteLine("--Player turn--");
       Console.WriteLine("PLayer HP is "+playerHP+". Enemy HP is "+enemyHP+".");

       Console.WriteLine("Enter 'a' to attack or 'h' to heal");
       string choice= Console.ReadLine();

        if (choice == "a")
        {
          enemyHP-=playerAttack;
          Console.WriteLine("Player attacks enermy "+ playerAttack+ " damage!");
        }
        else
        {
          playerHP+=healAmount;
          Console.WriteLine("Player restores "+ healAmount+ " health points!");
        }

        //ENEMY

        if(enemyHP > 0)
        {
          Console.WriteLine("--Enemy turn--");
          Console.WriteLine("PLayer HP is "+playerHP+". Enemy HP is "+enemyHP+".");

          int enemyChoice= randomnum.Next(0,2);

          if (enemyChoice == 0)
          {
            playerHP-=enemyAttack;
            Console.WriteLine("Enemy attacks "+enemyAttack+" damage!");
          }
          else
          {
            enemyHP+=healAmount;
            Console.WriteLine("Enemy restores "+healAmount+ " health points!");
          }

        }

      }

      if(playerHP>0)Console.WriteLine("Congrats! You Won");
      else Console.WriteLine("Better Luck Next Time!");

    }
  }

}
