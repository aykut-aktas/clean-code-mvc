using PasswordManager.Domain.Entities;
using PasswordManager.ViewModel.PasswordRecord;
using PasswordManager.ViewModel.User;
using System.Collections.Generic;

namespace PasswordManager.AutoMapperConfig
{
    /// <summary>
    /// Mapping Extensions
    /// </summary>
    public static class MappingExtensions
    {
        public static TDestination MapTo<TSource, TDestination>(this TSource source)
        {
            return AutoMapperConfiguration.Mapper.Map<TSource, TDestination>(source);
        }

        public static TDestination MapTo<TSource, TDestination>(this TSource source, TDestination destination)
        {
            return AutoMapperConfiguration.Mapper.Map(source, destination);
        }

        #region PasswordRecord
        public static PasswordRecordViewModel ToModel(this PasswordRecord entity)
        {
            return entity.MapTo<PasswordRecord, PasswordRecordViewModel>();
        }

        public static PasswordRecordListViewModel ToListModel(this PasswordRecord entity)
        {
            return entity.MapTo<PasswordRecord, PasswordRecordListViewModel>();
        }

        public static PasswordRecord ToEntity(this PasswordRecordViewModel model)
        {
            return model.MapTo<PasswordRecordViewModel, PasswordRecord>();
        }

        public static List<PasswordRecordViewModel> ToModel(this List<PasswordRecord> entities)
        {
            return entities.MapTo<List<PasswordRecord>, List<PasswordRecordViewModel>>();
        }

        public static List<PasswordRecordListViewModel> ToListModel(this List<PasswordRecord> entities)
        {
            return entities.MapTo<List<PasswordRecord>, List<PasswordRecordListViewModel>>();
        }

        public static List<PasswordRecord> ToEntity(this List<PasswordRecordViewModel> models)
        {
            return models.MapTo<List<PasswordRecordViewModel>, List<PasswordRecord>>();
        }

        #endregion

        #region User
        public static UserViewModel ToModel(this User entity)
        {
            return entity.MapTo<User, UserViewModel>();
        }

        public static User ToEntity(this UserViewModel model)
        {
            return model.MapTo<UserViewModel, User>();
        }

        public static User ToEntity(this RegisterViewModel model)
        {
            return model.MapTo<RegisterViewModel, User>();
        }

        public static User ToEntity(this LoginViewModel model)
        {
            return model.MapTo<LoginViewModel, User>();
        }

        public static List<UserViewModel> ToModel(this List<User> entities)
        {
            return entities.MapTo<List<User>, List<UserViewModel>>();
        }

        public static List<User> ToEntity(this List<UserViewModel> models)
        {
            return models.MapTo<List<UserViewModel>, List<User>>();
        }

        #endregion

        #region PasswordGenerator

        public static PasswordGeneratorModel ToPasswordGeneratorModel(this PasswordRecordViewModel model)
        {
            return model.MapTo<PasswordRecordViewModel, PasswordGeneratorModel>();
        }

        public static PasswordRecordViewModel ToPasswordRecordViewModel(this PasswordGeneratorModel model)
        {
            return model.MapTo<PasswordGeneratorModel, PasswordRecordViewModel>();
        }

        #endregion
    }
}