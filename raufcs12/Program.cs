using System;

namespace AlarmSecuritySystem
{
    public delegate void AlarmEventHandler();

    public class AlarmSystem
    {
        public event AlarmEventHandler AlarmStarted;

        public void StartAlarm()
        {
            Console.Clear();
            Console.WriteLine("\n=========================================");
            Console.WriteLine("ALARM AKTIVLESDI!");
            Console.WriteLine("=========================================");

            if (AlarmStarted != null)
            {
                AlarmStarted.Invoke();
            }
            else
            {
                Console.WriteLine("Diqqet: Hec bir xidmet alarm sistemine abune deyil!");
            }
            Console.WriteLine("\nArdi ucun bir duymeye sixin...");
            Console.ReadKey();
        }
    }

    public class SMSService
    {
        public void OnAlarmStarted()
        {
            Console.WriteLine("[SMS Service]: Sahibine tecili SMS gonderildi!");
        }
    }

    public class SecurityService
    {
        public void OnAlarmStarted()
        {
            Console.WriteLine("[Security Service]: Muhafize qrupu obyekte yonlendirildi!");
        }
    }

    public class FireDepartment
    {
        public void OnAlarmStarted()
        {
            Console.WriteLine("[Fire Department]: Yanginsonduren briqada yola dusdu!");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            AlarmSystem alarm = new AlarmSystem();
            SMSService sms = new SMSService();
            SecurityService security = new SecurityService();
            FireDepartment fire = new FireDepartment();

            int smsStatus = 0;
            int securityStatus = 0;
            int fireStatus = 0;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ALARM TEHLUKESIZLIK SISTEMI ===");

                if (smsStatus == 1)
                {
                    Console.WriteLine("1. SMS Service [ABUNEDIR]");
                }
                else
                {
                    Console.WriteLine("1. SMS Service [ABUNE DEYIL]");
                }

                if (securityStatus == 1)
                {
                    Console.WriteLine("2. Security Service [ABUNEDIR]");
                }
                else
                {
                    Console.WriteLine("2. Security Service [ABUNE DEYIL]");
                }

                if (fireStatus == 1)
                {
                    Console.WriteLine("3. Fire Department [ABUNEDIR]");
                }
                else
                {
                    Console.WriteLine("3. Fire Department [ABUNE DEYIL]");
                }

                Console.WriteLine("4. Alarmi ise sal");
                Console.WriteLine("0. Exit");
                Console.Write("\nSeciminiz: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        if (smsStatus == 0)
                        {
                            alarm.AlarmStarted += sms.OnAlarmStarted;
                            smsStatus = 1;
                            Console.WriteLine("\nSMS Service ugurla abune olundu!");
                        }
                        else
                        {
                            alarm.AlarmStarted -= sms.OnAlarmStarted;
                            smsStatus = 0;
                            Console.WriteLine("\nSMS Service abunelikden cixarildi!");
                        }
                        System.Threading.Thread.Sleep(1000);
                        break;

                    case "2":
                        if (securityStatus == 0)
                        {
                            alarm.AlarmStarted += security.OnAlarmStarted;
                            securityStatus = 1;
                            Console.WriteLine("\nSecurity Service ugurla abune olundu!");
                        }
                        else
                        {
                            alarm.AlarmStarted -= security.OnAlarmStarted;
                            securityStatus = 0;
                            Console.WriteLine("\nSecurity Service abunelikden cixarildi!");
                        }
                        System.Threading.Thread.Sleep(1000);
                        break;

                    case "3":
                        if (fireStatus == 0)
                        {
                            alarm.AlarmStarted += fire.OnAlarmStarted;
                            fireStatus = 1;
                            Console.WriteLine("\nFire Department ugurla abune olundu!");
                        }
                        else
                        {
                            alarm.AlarmStarted -= fire.OnAlarmStarted;
                            fireStatus = 0;
                            Console.WriteLine("\nFire Department abunelikden cixarildi!");
                        }
                        System.Threading.Thread.Sleep(1000);
                        break;

                    case "4":
                        alarm.StartAlarm();
                        break;

                    case "0":
                        Console.WriteLine("\nProqramdan cixilir...");
                        return;

                    default:
                        Console.WriteLine("\nYanlis secim! Yeniden cehd edin.");
                        System.Threading.Thread.Sleep(1000);
                        break;
                }
            }
        }
    }
}
