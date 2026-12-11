using AutoMapper;
using PasswordManager.Core.Security;
using PasswordManager.Domain.Entities;
using PasswordManager.ViewModel.PasswordRecord;
using PasswordManager.ViewModel.User;

namespace PasswordManager.AutoMapperConfig
{
    /// <summary>
    /// AutoMapper Configuration
    /// </summary>
    public static class AutoMapperConfiguration
    {
        public static void Init()
        {
            MapperConfiguration = new MapperConfiguration(cfg =>
            {
                #region PasswordRecord

                // PasswordRecord -> PasswordRecordViewModel
                cfg.CreateMap<PasswordRecord, PasswordRecordViewModel>()
                    .ForMember(dest => dest.Password, opt => opt.MapFrom(src => Encryptor.AesDecrypt(src.EncryptedPassword)))
                    .ForMember(dest => dest.PasswordStrength, opt => opt.Ignore())
                    .ForMember(dest => dest.ShowPassword, opt => opt.Ignore())
                    .ForMember(dest => dest.AvailableCategories, opt => opt.Ignore());

                // PasswordRecordViewModel -> PasswordRecord
                cfg.CreateMap<PasswordRecordViewModel, PasswordRecord>()
                    .ForMember(dest => dest.EncryptedPassword, opt => opt.MapFrom(src => Encryptor.AesEncrypt(src.Password)))
                    .ForMember(dest => dest.UserId, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                    .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
                    .ForMember(dest => dest.IsActive, opt => opt.Ignore());

                // PasswordRecord -> PasswordRecordListViewModel
                cfg.CreateMap<PasswordRecord, PasswordRecordListViewModel>()
                    .ForMember(dest => dest.MaskedPassword, opt => opt.MapFrom(src => "••••••••"))
                    .ForMember(dest => dest.SearchTerm, opt => opt.Ignore());

                #endregion

                #region User

                cfg.CreateMap<User, UserViewModel>();

                cfg.CreateMap<UserViewModel, User>()
                    .ForMember(dest => dest.Password, opt => opt.MapFrom(src => Encryptor.HashPassword(src.Password)))
                    .ForMember(dest => dest.CreatedOn, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedIp, opt => opt.Ignore())
                    .ForMember(dest => dest.LoginCount, opt => opt.Ignore())
                    .ForMember(dest => dest.LatestLoginDate, opt => opt.Ignore())
                    .ForMember(dest => dest.LatestLoginIp, opt => opt.Ignore())
                    .ForMember(dest => dest.ModifiedOn, opt => opt.Ignore())
                    .ForMember(dest => dest.Status, opt => opt.Ignore())
                    .ForMember(dest => dest.Type, opt => opt.Ignore());

                // Login işlemleri için
                cfg.CreateMap<User, LoginViewModel>().ReverseMap();

                cfg.CreateMap<User, RegisterViewModel>()
                    .ForMember(dest => dest.Password, opt => opt.Ignore())
                    .ForMember(dest => dest.ConfirmPassword, opt => opt.Ignore())
                    .ReverseMap()
                    .ForMember(dest => dest.Password, opt => opt.MapFrom(src => Encryptor.HashPassword(src.Password)));

                #endregion

                #region Password Generator

                cfg.CreateMap<PasswordRecordViewModel, PasswordGeneratorModel>()
                    .ForMember(dest => dest.Length, opt => opt.MapFrom(src => src.PasswordLength))
                    .ForMember(dest => dest.GeneratedPassword, opt => opt.Ignore())
                    .ForMember(dest => dest.IncludeUppercase, opt => opt.MapFrom(src => true))
                    .ForMember(dest => dest.IncludeLowercase, opt => opt.MapFrom(src => true))
                    .ReverseMap();

                #endregion
            });

            Mapper = MapperConfiguration.CreateMapper();
        }

        public static IMapper Mapper { get; private set; }

        public static MapperConfiguration MapperConfiguration { get; private set; }
    }
}