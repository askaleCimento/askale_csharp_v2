using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.Data.ResponseModels
{
    public class AdminUserSaveDto
    {
        public int? id { get; set; }
        public int? createdUserId { get; set; }
        public int? updatedUserId { get; set; }
        public string? createdDate { get; set; }
        public string? updateDate { get; set; }

        public bool? enabled { get; set; }

        public int? adminType { get; set; }

        public int? dataOrder { get; set; }

        public string? name { get; set; }

        public string? shortDescription { get; set; }

        public string? username { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public string? password { get; set; }

        public string? perNo { get; set; }

        public string? email { get; set; }

        public string? belgeNo { get; set; }

        public string? imageUrl { get; set; }

        public string? sapUser { get; set; }

        public string? phone { get; set; }

        public string? mobile { get; set; }

        public string? documentUserId { get; set; }

        public string? merni { get; set; }

        public string? mandt { get; set; }

        public string? pernr { get; set; }

        public string? werks { get; set; }

        public string? btrtl { get; set; }

        public string? btext { get; set; }

        public string? persg { get; set; }

        public string? pgtxt { get; set; }

        public string? persk { get; set; }

        public string? pktxt { get; set; }

        public string? orgeh { get; set; }

        public string? orgtx { get; set; }

        public string? plans { get; set; }

        public string? plstx { get; set; }

        public string? stell { get; set; }

        public string? stltx { get; set; }

        public string? kostl { get; set; }

        public string? cinsy { get; set; }

        public string? sstxt { get; set; }

        public string? waers { get; set; }

        public string? schem { get; set; }

        public string? bankl { get; set; }

        public string? bank { get; set; }

        public string? iban { get; set; }

        public string? slstext { get; set; }

        public string? kidem { get; set; }

        public string? eindt { get; set; }

        public string? bdate { get; set; }

        public string? fredk { get; set; }

        public string? bldgr { get; set; }

        public string? mrsta { get; set; }

        public string? numch { get; set; }

        public string? brpcl { get; set; }

        public string? adrfr { get; set; }

        public string? stat2 { get; set; }

        public string? statx { get; set; }

        public int? hrmanager { get; set; }

        public bool? hrchanger1 { get; set; }

        public bool? hrchanger2 { get; set; }

        public bool? hrchanger3 { get; set; }

        public bool? hrchanger4 { get; set; }

        public bool? hrchanger5 { get; set; }

        public int? sectionId { get; set; }

        public bool? approval { get; set; }

        public int? hrManagerId { get; set; }

        public int? hrmanager1 { get; set; }

        public int? hrmanager2 { get; set; }

        public int? hrmanager3 { get; set; }
        public int? hrmanager4 { get; set; }

        public int? hrmanager5 { get; set; }

        public int? hrvekalet1 { get; set; }

        public int? hrvekalet2 { get; set; }

        public int? hrvekalet3 { get; set; }

        public int? hrvekalet4 { get; set; }

        public int? hrvekalet5 { get; set; }

        public int? manager1 { get; set; }

        public int? manager2 { get; set; }

        public int? manager3 { get; set; }

        public int? manager4 { get; set; }

        public int? hremployer1 { get; set; }

        public int? hremployer2 { get; set; }

        public int? companyId { get; set; }

        public int? helpDeskRoleId { get; set; }

        public int? departmanId { get; set; }

        public int? calisanTuruId { get; set; }

        public int? roleId { get; set; }

        public int? izinOnayId { get; set; }

        public int? aracOnayId { get; set; }

        public string? izinGunleri { get; set; }
    }
}
