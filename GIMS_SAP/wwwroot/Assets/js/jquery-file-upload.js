(function($) {
  'use strict';
  if ($("#fileuploader").length) {
    $("#fileuploader").uploadFile({
      url: "../../../~/Assets/images/",
      fileName: "myfile"
    });
  }
})(jQuery);