/**
 * Created by zhujin on 2023/1/4.
 * 转载于 https://www.psvmc.cn/article/2022-09-29-js-calculate.html
 */
export default {
    num_add: (num1,num2) => {// 两个浮点数求和
        let r1,r2,m;
        try{
            r1 = num1.toString().split('.')[1].length;
        }catch(e){
            r1 = 0;
        }
        try{
            r2=num2.toString().split(".")[1].length;
        }catch(e){
            r2=0;
        }
        m=Math.pow(10,Math.max(r1,r2));
        return Math.round(num1*m+num2*m)/m;
    },
    num_subtract: (num1,num2) => {// 两个浮点数相减
        let r1,r2,m,n;
        try{
          r1 = num1.toString().split('.')[1].length;
        }catch(e){
          r1 = 0;
        }
        try{
          r2=num2.toString().split(".")[1].length;
        }catch(e){
          r2=0;
        }
        m=Math.pow(10,Math.max(r1,r2));
        n=(r1>=r2)?r1:r2;
        return Number((Math.round(num1*m-num2*m)/m).toFixed(n));
    },
    num_multiply: (num1,num2) => {// 两个浮点数相乘
        let m=0,s1=num1.toString(),s2=num2.toString(); 
        try{m+=s1.split(".")[1].length}catch(e){};
        try{m+=s2.split(".")[1].length}catch(e){};
        return Number(s1.replace(".",""))*Number(s2.replace(".",""))/Math.pow(10,m);
    },
    num_divide: (num1,num2) => {// 两个浮点数相除
        let t1,t2,r1,r2;
        try{
          t1 = num1.toString().split('.')[1].length;
        }catch(e){
          t1 = 0;
        }
        try{
          t2=num2.toString().split(".")[1].length;
        }catch(e){
          t2=0;
        }
        r1=Number(num1.toString().replace(".",""));
        r2=Number(num2.toString().replace(".",""));
        return (r1/r2)*Math.pow(10,t2-t1);
    }
}