
using DataLogicLayer.Models;
using PersonalMovieTracker.DataAccess;
using System;
using System.Collections.Generic;

namespace PersonalMovieTracker.BusinessLogic
{
    public class AccountService
    {
        private readonly AccountRepository accountRepository;

        public AccountService()
        {
            accountRepository = new AccountRepository();
        }

        public bool CreateAccount(List<Account> accounts, string username, string password)
        {
            foreach (Account account in accounts)
            {
                if (account.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            Account newAccount = new Account
            {
                Username = username,
                Password = password
            };

            try
            {
                newAccount.AccountID = accountRepository.CreateAccount(newAccount);
                accounts.Add(newAccount);
                return true;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                return false;
            }
        }

        public int LoginUser(List<Account> accounts, string username, string password)
        {
            for (int i = 0; i < accounts.Count; i++)
            {
                if (username == accounts[i].Username &&
                    password == accounts[i].Password)
                {
                    return i;
                }
            }

            return -1;
        }

        public List<Account> LoadAccounts()
        {
            return accountRepository.LoadAccounts();
        }

        public void SaveAccounts(List<Account> accounts)
        {
            accountRepository.SaveAccounts(accounts);
        }
        public void DeleteAccount(int accountID)
        {
            accountRepository.DeleteAccount(accountID);
        }
    }
}

