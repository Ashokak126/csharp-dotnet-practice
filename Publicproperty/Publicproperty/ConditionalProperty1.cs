using System;

namespace Publicproperty
{
	internal class Account
	{
		private bool _status;
		private int _balance;

		public Account()
		{
			_status = false;
			_balance = 5000;
		}

		public bool Status
		{
			get
			{
				return _status;
			}
			set
			{
				_status = value;
			}
		}

		public int Balance
		{
			get
			{
				if (_status == true)
				{
					return _balance;
				}
				else
				{
					return 0;
				}
			}
			set
			{
				if (_status == true && value >= 500)
				{
					_balance = value;
				}
			}
		}

		static void Main()
		{
			Account a = new Account();

			Console.WriteLine($"Balance (Status false): {a.Balance}");

			a.Status = true;

			Console.WriteLine($"Balance (Status true): {a.Balance}");

			a.Balance = 300;

			Console.WriteLine($"After setting 300: {a.Balance}");

			a.Balance = 8000;

			Console.WriteLine($"After setting 8000: {a.Balance}");

			Console.ReadLine();
		}
	}
}