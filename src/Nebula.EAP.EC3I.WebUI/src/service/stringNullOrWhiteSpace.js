String.prototype.isNullOrWhiteSpace = function()
{
    if(this===undefined) return true;
    if(this.trim()==="") return true;
    if(this===null) return true;
    return false;
};
String.prototype.equalStr = function(str)
{
    if(this===undefined) return false;
    if(this.trim()==="") return false;
    if(this===null) return false;
    if(str===undefined) return false;
    if(str.trim()==="") return false;
    if(str===null) return false;
    return this === str;
};
String.prototype.strIsNumber = function() {
    if (parseFloat(this).toString() == "NaN") {
        return false;
    } else {
        return true;
    }
}
