#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class AdminUserDto
{
    public int Id { get; set; }

    public int adminType { get; set; }

    public int roleId { get; set; }

    public int? adminUserGroupId { get; set; }

    public int? helpDeskRoleId { get; set; }

    public int companyId { get; set; }

    public int dataOrder { get; set; }

    public string name { get; set; } = null!;

    public string shortDescription { get; set; } = null!;

    public string username { get; set; } = null!;

    public string password { get; set; } = null!;

    public string belgeNo { get; set; } = null!;

    public string perNo { get; set; } = null!;

    public string email { get; set; } = null!;

    public string imageUrl { get; set; } = null!;

    public string sapUser { get; set; } = null!;

    public string phone { get; set; } = null!;

    public string mobile { get; set; } = null!;

    public string documentUserId { get; set; } = null!;

    public string merni { get; set; } = null!;

    public string mandt { get; set; } = null!;

    public string pernr { get; set; } = null!;

    public string ename { get; set; } = null!;

    public string werks { get; set; } = null!;

    public string name1 { get; set; } = null!;

    public string btrtl { get; set; } = null!;

    public string btext { get; set; } = null!;

    public string persg { get; set; } = null!;

    public string pgtxt { get; set; } = null!;

    public string persk { get; set; } = null!;

    public string pktxt { get; set; } = null!;

    public string orgeh { get; set; } = null!;

    public string orgtx { get; set; } = null!;

    public string plans { get; set; } = null!;

    public string plstx { get; set; } = null!;

    public string stell { get; set; } = null!;

    public string stltx { get; set; } = null!;

    public string kostl { get; set; } = null!;

    public string cinsy { get; set; } = null!;

    public string sstxt { get; set; } = null!;

    public string waers { get; set; } = null!;

    public string schem { get; set; } = null!;

    public string bankl { get; set; } = null!;

    public string bankn { get; set; } = null!;

    public string iban { get; set; } = null!;

    public string slstext { get; set; } = null!;

    public string kidem { get; set; } = null!;

    public DateTime? eindt { get; set; }

    public DateTime? bdate { get; set; }

    public DateTime? fredk { get; set; }

    public string bldgr { get; set; } = null!;

    public string mrsta { get; set; } = null!;

    public string numch { get; set; } = null!;

    public string brpcl { get; set; } = null!;

    public string adrfr { get; set; } = null!;

    public string stat2 { get; set; } = null!;

    public string statx { get; set; } = null!;

    public int? departmanId { get; set; }

    public int? manager1 { get; set; }

    public int? manager2 { get; set; }

    public int? manager3 { get; set; }

    public int? manager4 { get; set; }

    public int? hremployer1 { get; set; }

    public int? hremployer2 { get; set; }

    public int? calisanTuruId { get; set; }

    public int? hrmanager { get; set; }

    public int? hrmanager1 { get; set; }

    public int? hrvekalet1 { get; set; }

    public int? hrmanager2 { get; set; }

    public int? hrvekalet2 { get; set; }

    public int? hrmanager3 { get; set; }

    public int? hrvekalet3 { get; set; }

    public int? hrmanager4 { get; set; }

    public int? hrvekalet4 { get; set; }

    public int? hrmanager5 { get; set; }

    public int? hrvekalet5 { get; set; }

    public bool? hrchanger1 { get; set; }

    public bool? hrchanger2 { get; set; }

    public bool? hrchanger3 { get; set; }

    public bool? hrchanger4 { get; set; }

    public bool? hrchanger5 { get; set; }

    public int? sectionId { get; set; }

    public bool approval { get; set; }

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public int? izinOnayId { get; set; }

    public string bank { get; set; } = null!;

    public int? aracOnayId { get; set; }

}
