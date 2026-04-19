/// <reference path="../../lib/jquery/dist/jquery.js" />


//自定义Filter_data 对时间进行格式化
function filter_data()
{
    return function (val) {
        var result = "";
        if (val) {
            var date = new Date(val);
            result = date.getFullYear() + "-" + (date.getMonth() + 1) + "-" + date.getDate() + " " + date.getHours() + ":" + date.getMinutes() + ":" + date.getSeconds();
        }
        return result;
    }
}

//业务类型格式化
function BussinessFormat(val) {
    var result = "";
    $.each(BussinessData, function (index, item) {
        if (item.bussinesS_ID == val) {
            result = item.bussinesS_NAME;
            return;
        }
    })
    return result;
}

//状态格式化
function StatusFormat(val) {
    var result = "";
    $.each(BillState, function (index, item) {
        if (item.paraM_CODE == val) {
            result = item.paraM_NAME;
            return;
        }
    })
    return result;
}

//成型调度状态
function getstateimg(state) {
    var img = "";
    switch (state) {
        case 1: img = "<img src=\"/images/icongreen.png\" width=\"24px\" margin-top=\"5px\" height=\"24px\" alt=\"已恢复\" title=\"已恢复\" />"; break;
        case 0: img = "<img src=\"/images/iconred.png\" width=\"24px\" margin-top=\"5px\" height=\"24px\" alt=\"故障\" title=\"故障\" />"; break;
    }
    return img;
}

//将form表单中获取到的json对象转换成实体
$.fn.SerializeObject = function () {
    var o = {};
    var a = this.serializeArray();
    $.each(a, function () {
        if (o[this.name]) {
            if (!o[this.name].push) {
                o[this.name] = [o[this.name]];
            }
            o[this.name].push(this.value || '');
        } else {
            o[this.name] = this.value || '';
        }
    });
    return o;
}

//将ParameCode转换成ParameName
$.fn.FormatParam = function (ParamType, Code)
{
    var result = "";
    var seadata = { "paramType": ParamType, "code": Code }
    $.ajax({
        url: "/Account/GetParamName/",
        type: "Post",
        data: seadata,
        success: function (data) {
            result = data;
        },
        error: function () {
            result =  ""; 
        }
    });
    return result;
}

//通过工单状态判断
function IsShowBtn(TransStatus)
{
    $(".SltProduct").hide();
    $(".Save").hide();
    $(".Affirm").hide();
    $(".Cancel").hide();
    $(".Finish").hide();
    $(".Delete").hide();
    switch (TransStatus)
    {
        case "":
            $(".SltProduct").show();
            $(".Save").show();
            break;
        case "New":
            $(".SltProduct").show();
            $(".Save").show();
            $(".Affirm").show();
            $(".Cancel").show();
            $(".Delete").show();
            break;
        case "Affirm":
            $(".Finish").show();
            break;
        case "Over":
            break;
    }
}

//控制操作按钮的显示和隐藏
function InitOption()
{
    var current_url;
    var optionCount;
    var cNode = window.parent.document.getElementById("min_title_list").getElementsByTagName("li");
    for (var i = 0; i < cNode.length; i++) {

        if (cNode[i].getAttribute("class") == "active") {
            current_url = cNode[i].firstChild.getAttribute("data-href");
        }
    }
    var data = { "current_url": current_url };
    $.ajax({
        url: "/SysRole/GetOptionAuth/",
        type: "Post",
        data: data,
        success: function (result) {
            $.each(result, function (n, value) {
                if (value.auth == false) {
                    $("."+ value.action).hide();
                }
            })
        }
    })
    
}


//angular.bootstrap(document.body, ['myApp']);
// js构建form表单，以Post方式提交用于导出文件
// 2017-02-23 lzh
function construtForm(actionUrl, params, target) {
    var tempform = document.createElement("form");
    tempform.style.display = 'none';
    tempform.action = actionUrl;
    tempform.method = "post";
    if (target) {
        tempform.target = target;
    }
    for (var key in params) {
        var input = document.createElement("input");
        input.type = "hidden";
        input.name = key;
        input.value = params[key];
        tempform.appendChild(input);
    }
    var opt = document.createElement("input");
    opt.type = "submit";
    tempform.appendChild(opt);
    document.body.appendChild(tempform);
    tempform.submit();
    document.body.removeChild(tempform);
}


//初始化时间
function SetSearchInitDate(difDays) {
    var sd = new Date();
    var ed = new Date();
    sd.setDate(ed.getDate() - difDays);
    var sy = sd.getFullYear();
    var sm = sd.getMonth() + 1;
    var sdd = sd.getDate();
    if (sm >= 1 && sm <= 9) {
        sm = "0" + sm;
    }
    if (sdd >= 0 && sdd <= 9) {
        sdd = "0" + sdd;
    }
    var ed = new Date();
    ed.setDate(ed.getDate() + 1);
    var ey = ed.getFullYear();
    var em = ed.getMonth() + 1;
    var edd = ed.getDate();
    if (em >= 1 && em <= 9) {
        em = "0" + em;
    }
    if (edd >= 0 && edd <= 9) {
        edd = "0" + edd;
    }
    $("#txtStartDate").val(sy + "-" + sm + "-" + sdd);
    $("#txtEndDate").val(ey + "-" + em + "-" + edd);
}


function SetSearchInitCurrentDate() {
    var time = new Date();
    var ty = time.getFullYear();
    var tm = time.getMonth() + 1;
    var tdd = time.getDate();
    if (tm >= 1 && tm <= 9) {
        tm = "0" + tm;
    }
    if (tdd >= 0 && tdd <= 9) {
        tdd = "0" + tdd;
    }
    $("#txtStartDate").val(ty + "-" + tm + "-" + tdd);
    $("#txtEndDate").val(ty + "-" + tm + "-" + tdd);
}

//时间格式化
function DateFormatStr(val) {
    var result = "";
    if (val) {
        var date = new Date(val);
        var Month = "";
        var Day = "";
        var Hours = "";
        var Min = "";
        var Seconds = "";
        if (date.getMonth() < 10) {
            Month = "0" + (date.getMonth() + 1);
        }
        else {
            Month = date.getMonth()+1;
        }
        if (date.getDate() < 10) {
            Day = "0" + date.getDate();
        }
        else {
            Day = date.getDate();
        }
        if (date.getHours() < 10) {
            Hours = "0" + date.getHours();
        }
        else {
            Hours = date.getHours();
        }
        if (date.getMinutes() < 10) {
            Min = "0" + date.getMinutes();
        }
        else {
            Min = date.getMinutes();
        }
        if (date.getSeconds() < 10) {
            Seconds = "0" + date.getSeconds();
        }
        else {
            Seconds = date.getSeconds();
        }
        result = date.getFullYear() + "-" + Month + "-" + Day + " " + Hours + ":" + Min + ":" + Seconds;
    }
    return result;
}

//时间格式化2
function DateFormatStr2(val) {
    var result = "";
    if (val) {
        var date = new Date(val);
        var Month = "";
        var Day = "";
        if (date.getMonth() < 10) {
            Month = "0" + (date.getMonth() + 1);
        }
        else {
            Month = date.getMonth()+1;
        }
        if (date.getDate() < 10) {
            Day = "0" + date.getDate();
        }
        else {
            Day = date.getDate();
        }
        result = date.getFullYear() + "-" + Month + "-" + Day;
    }
    return result;
}


function RequestParamFormat(message) {
    if (message == "EnfonMsg_0000") return "成功：程序处理正常";
    else if (message == "EnfonMsg_0001") return "失败：程序抛出异常，请查看返回值的具体异常信息";
    else if (message == "EnfonMsg_0002") return "失败：传入的物料信息储位已分配";
    else if (message == "EnfonMsg_0003") return "失败：传入参数 materialInfo 为空";
    else if (message == "EnfonMsg_0004") return "失败：无有效的可用位置信息";
    else if (message == "EnfonMsg_0005") return "失败：无有效的可用库存信息";
    else if (message == "EnfonMsg_0006") return "失败：当前业务关联方向无具体实现";
    else if (message == "EnfonMsg_0007") return "失败：传入的物料信息不存在物料表中";
    else if (message == "EnfonMsg_0008") return "失败：当前物料条码ID不存在物料条码表中";
    else if (message == "EnfonMsg_0009") return "失败：当前请求关联的子母车任务数已达到最大";
    else return "";
}


//获取url参数
function IFBack() {
    var reg = new RegExp("(^|&)" + "IFBack" + "=([^&]*)(&|$)");
    var r = window.location.search.substr(1).match(reg);
    if (r != null) return unescape(r[2]); return null;
};



