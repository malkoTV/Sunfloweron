public class Invite
{
      public string Code { get; set; }
      
      public string PlayerName { get; set; }

      public Invite(string playerName, string code)
      {
            Code = code;
            PlayerName = playerName;
      }

      public Invite()
      {
            
      }
}