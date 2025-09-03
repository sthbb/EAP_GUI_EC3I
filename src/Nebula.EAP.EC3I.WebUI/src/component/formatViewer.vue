<template>
  <div style="height: 100%">
    <!-- <el-input
      v-show="format == 'Text'"
      ref="textInput"
      type="textarea"
      v-model="value"
      style="height: 100%"
      resize="none"
    >
    </el-input> -->
    <iframe
      ref="iframe"
      border="0"
      style="height: 100%; width: 100%; border: 1px solid #efefef;"
    >
    </iframe>
  </div>
</template>
<script>
// import ace from "brace/index";
// import "brace/ext/emmet";
// import "brace/ext/language_tools";
// import "brace/mode/json";
// import "brace/mode/xml";
// import "brace/mode/text";
// import "brace/snippets/javascript";
// import "brace/snippets/xml";
// import "brace/snippets/text";
// import "brace/theme/sqlserver";
import vkbeautify from "vkbeautify";
export default {
  data() {
    return {
      format: null,
      value: null,
      originalValue: null,
      unload: false,
      isAutoWrap: true,
      keyword: null,
    };
  },
  methods: {
    setValue(value, format, isChange, isAutoWrap) {
      if (
        this.$editor &&
        this.$refs.iframe.contentDocument.body.childNodes.length == 0
      ) {
        this.$editor = null;
        this.initIframe();
      }
      this.originalValue = value;
      this.isAutoWrap = isAutoWrap;
      if (!this.$editor) {
        this.format = format;
        this.unload = true;
      } else if (isChange) {
        this.changeFormat(format);
      } else {
        this.format = format;
        this.loadValue();
      }
    },
    changeFormat(format) {
      if (this.format == format) {
        return;
      }
      this.format = format;
      this.loadValue();
    },
    getFormat() {
      return this.format;
    },
    loadValue() {
      this.unload = false;
      if (this.format == "Text") {
        this.value = this.originalValue;
        this.$editor.session.setMode("ace/mode/text");
      } else if (this.format == "Json") {
        this.value = vkbeautify.json(this.originalValue);
        this.$editor.session.setMode("ace/mode/json");
      } else if (this.format == "Xml") {
        this.value = vkbeautify.xml(this.originalValue);
        this.$editor.session.setMode("ace/mode/xml");
      }
      this.$editor.session.setValue(this.value);
      this.$editor.session.setUseWrapMode(this.isAutoWrap);
    },
    setSize(height, paddingTop) {
      //   this.$el.style.width = `${width}px`;
      this.$el.style.height = `${height}px`;
      this.$el.style.paddingTop = `${paddingTop}px`;
    },
    setSizeBypercent(height,paddingTop){
      this.$el.style.height = `${height}%`;
      this.$el.style.paddingTop = `${paddingTop}px`;
    },
    getValue(isMin) {
      let tempValue = this.$editor.session.getValue();
      if (isMin) {
        if (this.format == "Json") {
          tempValue = vkbeautify.jsonmin(tempValue);
        } else if (this.format == "Xml") {
          tempValue = vkbeautify.xmlmin(tempValue, true);
        }
      }
      return tempValue;
    },
    setAutoWrap(isAutoWrap) {
      this.$editor.session.setUseWrapMode(isAutoWrap);
      this.isAutoWrap = isAutoWrap;
    },
    search(keyword, isBackwards) {
      if (keyword == this.keyword) {
        return false;
      }
      this.keyword = keyword;
      this.$editor.find(keyword, {
        backwards: isBackwards,
        wrap: true,
        caseSensitive: false,
        wholeWord: false,
        regExp: false,
      });
      return true;
    },
    searchNext(keyword) {
      console.log("next");
      if (!this.search(keyword, false)) {
        this.$editor.findNext();
      }
    },
    searchPrevious(keyword) {
      console.log("previous");
      if (!this.search(keyword, true)) {
        this.$editor.findPrevious();
      }
    },
    initIframe() {
      //添加样式
      this.$refs.iframe.contentDocument.body.style.padding = "0px";
      this.$refs.iframe.contentDocument.body.style.margin = "0px";
      let idoc = this.$refs.iframe.contentDocument;
      let iWin = this.$refs.iframe.contentWindow;
      function loadJS(path, callback) {
        var stag = idoc.createElement("script");
        stag.setAttribute("type", "text/javascript");
        stag.setAttribute("src", path);
        stag.onload = function () {
          //   console.log(this.getAttribute("src"));
          callback && callback();
        };
        idoc.head.appendChild(stag);
      }
      loadJS("/content/ace/ace.js", initEditor);
      let me = this;
      function initEditor() {
        let div = idoc.createElement("div");
        div.style.position = "absolute";
        div.style.height = "100%";
        div.style.width = "100%";
        idoc.body.appendChild(div);
        let editor = iWin.ace.edit(div);
        editor.$blockScrolling = Infinity;
        editor.setTheme("ace/theme/sqlserver");
        editor.setShowPrintMargin(false);
        editor.setFontSize("16px");
        editor.setOption({
          enableBasicAutocompletion: true,
          enableSnippets: true,
          enableLiveAutocompletion: true,
        });
        me.$editor = editor;
        if (me.unload) {
          me.loadValue();
        }
      }
    },
  },
  mounted() {
    this.$nextTick(() => {
      this.initIframe();
    });
  },
};
</script>