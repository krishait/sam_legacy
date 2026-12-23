mergeInto(LibraryManager.library, {
  SamWebBoot_SetProgress: function (stage, progress01, loadedCount, totalCount) {
    if (window._samWebBoot && typeof window._samWebBoot.update === "function") {
      window._samWebBoot.update(stage, progress01, loadedCount, totalCount);
    }
  },

  SamWebBoot_Hide: function () {
    if (window._samWebBoot && typeof window._samWebBoot.hide === "function") {
      window._samWebBoot.hide();
    }
  }
});
