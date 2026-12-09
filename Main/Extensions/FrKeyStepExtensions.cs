using Main.Dtos;
using Mapster;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Extensions
{
    public static class FrKeyStepExtensions
    {
        public static List<FrKey_Step> HideName(this List<FrKey_Step> list, bool isHideName = true)
        {
            if (list == null) return new List<FrKey_Step>();
            // Mapster tự động clone nguyên cục List sang vùng nhớ mới (thêm cột thoải mái không cần sửa code)
            var clonedList = list.Adapt<List<FrKey_Step>>();

            // Gán cờ cho list độc lập
            foreach (var item in clonedList)
            {
                item.IsHideName = isHideName;
            }

            return clonedList;
        }
        public static string ToSerialize(this List<FrKey_Step> list, bool isHideName = true)
        {
            return JsonConvert.SerializeObject(list.HideName(isHideName));
        }
    }
}
