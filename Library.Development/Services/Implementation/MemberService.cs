using Library.Development.Models;
using Library.Development.Repositories.Interface;
using Library.Development.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Development.Services.Implementation
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return _memberRepository.GetAllMembersAsync();
        }

        public Task<Member> GetMemberByIdAsync(int memberId)
        {
            return _memberRepository.GetMemberByIdAsync(memberId);
        }

        public Task<bool> AddMemberAsync(Member member)
        {
            return _memberRepository.AddMemberAsync(member);
        }

    }
}
