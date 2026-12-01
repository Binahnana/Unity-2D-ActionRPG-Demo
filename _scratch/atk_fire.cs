var go = GameObject.Find("Player");
go.GetComponent<Animator>().SetTrigger("Isattack");
return "已触发 Isattack";