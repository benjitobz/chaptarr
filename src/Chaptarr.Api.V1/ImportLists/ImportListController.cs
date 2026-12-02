using System;
<<<<<<< HEAD
using System.Collections.Generic;
using System.Linq;
=======
using NzbDrone.Core.ThingiProvider;
using FluentValidation;
using FluentValidation.Results;
using NzbDrone.Core.Books;
>>>>>>> origin/develop
using Chaptarr.Http;
using Microsoft.AspNetCore.Mvc;
using NzbDrone.Core.Datastore;
using NzbDrone.Core.ImportLists;
<<<<<<< HEAD
using NzbDrone.Core.ImportLists.Items;
using NzbDrone.Core.MediaCover;
using NzbDrone.Core.Validation;
using NzbDrone.Core.Validation.Paths;
=======
using NzbDrone.Core.Profiles.Metadata;
using NzbDrone.Core.Profiles.Qualities;
using NzbDrone.Core.RootFolders;
>>>>>>> origin/develop

namespace Chaptarr.Api.V1.ImportLists
{
    [V1ApiController]
    public class ImportListController : ProviderControllerBase<ImportListResource, ImportListBulkResource, IImportList, ImportListDefinition>
    {
        public static readonly ImportListResourceMapper ResourceMapper = new();
        private readonly Lazy<IQualityProfileService> _qualityProfileService;
        private readonly Lazy<IMetadataProfileService> _metadataProfileService;

        private readonly IImportListItemService _importListItemService;
        private readonly IMapCoversToLocal _coverMapper;

        public ImportListController(IImportListFactory importListFactory,
<<<<<<< HEAD
                                    IImportListItemService importListItemService,
                                    IMapCoversToLocal coverMapper,
                                    QualityProfileExistsValidator qualityProfileExistsValidator,
                                    MetadataProfileExistsValidator metadataProfileExistsValidator)
            : base(importListFactory, "importlist", ResourceMapper, BulkResourceMapper)
        {
            _importListItemService = importListItemService;
            _coverMapper = coverMapper;

            var requiresGenericAddedAuthorSettings = (ImportListResource r) =>
                r?.Implementation != "HardcoverLibraryImportList" &&
                r?.Implementation != "GoodreadsBookshelf" &&
                r?.Implementation != "GoodreadsListImportList" &&
                r?.Implementation != "GoodreadsSeriesImportList";

            SharedValidator.When(requiresGenericAddedAuthorSettings, () =>
=======
            Lazy<IQualityProfileService> qualityProfileService,
            Lazy<IMetadataProfileService> metadataProfileService,
            Lazy<IRootFolderService> rootFolderService)
            : base(importListFactory, "importlist", ResourceMapper, new ImportListBulkResourceMapper(qualityProfileService, metadataProfileService, rootFolderService))
        {
            _qualityProfileService = qualityProfileService;
            _metadataProfileService = metadataProfileService;
            SharedValidator.RuleFor(resource => resource.ShouldMonitor)
                .Must(policy => Enum.IsDefined(typeof(ImportListMonitorType), policy))
                .WithMessage("Monitoring must be None, SpecificBook, or EntireAuthor");
            // Disabled providers skip Test, but their saved destinations must still be valid.
            SharedValidator.RuleFor(resource => resource).Custom((resource, context) =>
>>>>>>> origin/develop
            {
                if (resource.EnableAutomaticAdd || ProviderConfigTypeCache.Find(resource.ConfigContract) == null) return;
                var definition = ResourceMapper.ToModel(resource);
                if (definition.Id > 0)
                {
                    definition.PreserveMonitoringOptions(importListFactory.Get(definition.Id));
                    resource.MonitoringOptions = definition.MonitoringOptions;
                }
                foreach (var failure in DualMediaImportListActions.ValidateCreationSettings(definition))
                    context.AddFailure(failure);
                foreach (var failure in DualMediaImportListActions.ValidateCreationProfiles(definition, qualityProfileService, metadataProfileService))
                    context.AddFailure(failure);
            });
            SharedValidator.When(resource => resource.MonitoringOptions != null, () =>
            {
                SharedValidator.RuleFor(resource => resource.MonitoringOptions.AudiobookMonitor)
                    .Must(IsSupportedInitialPolicy).WithMessage("Initial monitoring must be All, Missing, Existing, None, SpecificBook, or null");
                SharedValidator.RuleFor(resource => resource.MonitoringOptions.EbookMonitor)
                    .Must(IsSupportedInitialPolicy).WithMessage("Initial monitoring must be All, Missing, Existing, None, SpecificBook, or null");
                SharedValidator.RuleFor(resource => resource.MonitoringOptions.AudiobookMonitorNewItems)
                    .Must(policy => !policy.HasValue || Enum.IsDefined(typeof(NewItemMonitorTypes), policy.Value));
                SharedValidator.RuleFor(resource => resource.MonitoringOptions.EbookMonitorNewItems)
                    .Must(policy => !policy.HasValue || Enum.IsDefined(typeof(NewItemMonitorTypes), policy.Value));
            });
        }

        private static bool IsSupportedInitialPolicy(MonitorTypes? policy) => !policy.HasValue ||
            policy.Value is MonitorTypes.All or MonitorTypes.Missing or MonitorTypes.Existing or MonitorTypes.None or MonitorTypes.SpecificBook;

        protected override void Validate(ImportListDefinition definition, bool includeWarnings, ImportListDefinition existing, bool willRunProviderTest)
        {
            definition.PreserveMonitoringOptions(existing);
            if (!willRunProviderTest)
            {
                VerifyValidationResult(new ValidationResult(DualMediaImportListActions.ValidateCreationSettings(definition)), includeWarnings);
                VerifyValidationResult(new ValidationResult(DualMediaImportListActions.ValidateCreationProfiles(definition, _qualityProfileService, _metadataProfileService)), includeWarnings);
            }
            base.Validate(definition, includeWarnings, existing, willRunProviderTest);
        }

        [HttpGet("{id:int}/items")]
        public PagingResource<ImportListItemResource> GetItems([FromRoute] int id, [FromQuery] PagingRequestResource paging, [FromQuery] bool refresh = false)
        {
            return Page(_importListItemService.GetItems(id, refresh), paging);
        }

        [HttpGet("items")]
        public PagingResource<ImportListItemResource> GetAllItems([FromQuery] PagingRequestResource paging, [FromQuery] bool refresh = false)
        {
            return Page(_importListItemService.GetAllItems(refresh), paging);
        }

        private PagingResource<ImportListItemResource> Page(List<ImportListItem> items, PagingRequestResource paging)
        {
            var page = Math.Max(paging.Page ?? 1, 1);
            var pageSize = Math.Max(paging.PageSize ?? 10, 1);

            return new PagingResource<ImportListItemResource>
            {
                Page = page,
                PageSize = pageSize,
                SortKey = "dateAdded",
                SortDirection = SortDirection.Descending,
                TotalRecords = items.Count,
                Records = items.Skip((page - 1) * pageSize).Take(pageSize).Select(ToResourceWithLocalCovers).ToList()
            };
        }

        private ImportListItemResource ToResourceWithLocalCovers(ImportListItem item)
        {
            var resource = item.ToResource();

            if (item.BookId.HasValue)
            {
                _coverMapper.ConvertToLocalUrls(item.BookId.Value, MediaCoverEntity.Book, resource.Images);
            }

            return resource;
        }
    }
}
