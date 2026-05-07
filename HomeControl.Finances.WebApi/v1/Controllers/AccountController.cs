using AutoMapper;
using HomeControl.Finances.Infrastructure.Persistence.AccountData.Entity;
using HomeControl.Finances.Infrastructure.Persistence.AccountData.Repository;
using HomeControl.Finances.WebApi.v1.Infrastructure.Controllers;
using HomeControl.Finances.WebApi.v1.Infrastructure.Filters;
using HomeControl.Finances.WebApi.v1.Message.AccountMessage;
using Microsoft.AspNetCore.Mvc;

namespace HomeControl.Finances.WebApi.v1.Controllers
{
    [ApiController]
    [Route("api/v1/Account")]
    [FinancesAuthorizeFilter]
    public class AccountController(IAccountRepository repository, IMapper mapper) : BaseController
    {
        protected readonly IAccountRepository Repository = repository;
        protected readonly IMapper Mapper = mapper;

        [HttpGet]
        public virtual ActionResult Get()
        {
            var user = GetUser();
            var entity = Repository.GetAll(user.Id);
            return Ok(entity);

        }

        [HttpGet]
        [Route("{id}")]
        public virtual ActionResult Get(int id)
        {
            var user = GetUser();
            var entity = Repository.Get(id, user.Id);
            return Ok(entity);
        }

        [HttpPost]
        public virtual ActionResult Post(AccountRequest request)
        {
            if(!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            AccountEntity entity = Mapper.Map<AccountEntity>(request);

            var user = GetUser();
            if(entity.OwnerId != entity.OwnerId)    
            Repository.Insert(entity, user.Id);
            return Ok(entity);
        }

        [HttpPut]
        public virtual ActionResult Put(AccountRequest request)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            AccountEntity entity = Mapper.Map<AccountEntity>(request);

            Repository.Update(entity);
            return NoContent();
        }

        [HttpDelete]
        public virtual ActionResult Delete(int id)
        {
            Repository.Delete(id);
            return NoContent();
        }
    }
}
